Ext.namespace('App.util');

App.util.AuthService = function(api){
    this.api = api;
    // in-memory access token (not persisted)
    this._accessToken = null;
    this._refreshing = false;
    this._refreshQueue = [];
};

App.util.AuthService.prototype = {
    setAccessToken: function(token){
        this._accessToken = token;
    },
    getAccessToken: function(){
        return this._accessToken;
    },
    login: function(credentials, cb){
        var me = this;
        // ensure device is sent (backend may validate it); use userAgent as default
        credentials = credentials || {};
        if (!credentials.Device && !credentials.device) {
            credentials.Device = navigator.userAgent || 'web';
        }
        me.api.request({
            url: '/auth/login',
            method: 'POST',
            jsonData: credentials,
            success: function(resp){
                var data = Ext.decode(resp.responseText);
                me.setAccessToken(data.accessToken);
                // extract tenant id from JWT and store for store queries
                try {
                    var token = data.accessToken || me.getAccessToken();
                    if (token) {
                        var parts = token.split('.');
                        if (parts.length >= 2) {
                            var payload = parts[1].replace(/-/g, '+').replace(/_/g, '/');
                            while (payload.length % 4) payload += '=';
                            var json = Ext.decode(window.atob(payload));
                            me._tenantId = json.tenant_id || json.tenantId || null;
                            me._userName = json.name || json.email || null;
                        }
                    }
                } catch(e){}
                // assume refresh token set as HttpOnly cookie by backend
                cb && cb(true, data);
            },
            failure: function(resp){
                // try to extract server error message
                var msg = 'Erro de autenticação';
                try{
                    if (resp && resp.responseText){
                        var json = Ext.decode(resp.responseText);
                        if (json && (json.error || json.message)) msg = json.error || json.message;
                    }
                }catch(e){}
                cb && cb(false, { raw: resp, message: msg });
            }
        });
    },
    attemptRefresh: function(cb){
        var me = this;
        if (me._refreshing){
            me._refreshQueue.push(cb);
            return;
        }
        me._refreshing = true;
        me.api.request({
            url: '/auth/refresh',
            method: 'POST',
            jsonData: {},
            success: function(resp){
                var data = Ext.decode(resp.responseText);
                me.setAccessToken(data.accessToken);
                me._refreshing = false;
                cb && cb(true);
                // flush queue
                Ext.each(me._refreshQueue, function(f){ try{ f(true); }catch(e){} });
                me._refreshQueue = [];
            },
            failure: function(){
                me._refreshing = false;
                cb && cb(false);
                Ext.each(me._refreshQueue, function(f){ try{ f(false); }catch(e){} });
                me._refreshQueue = [];
            }
        });
    },
    logout: function(){
        this._accessToken = null;
        // optionally call backend to clear refresh cookie
        this.api.request({ url: '/auth/logout', method: 'POST' });
    },
    // parse JWT to extract roles and claims (simple base64 decode)
    getRoles: function(){
        var token = this.getAccessToken();
        if (!token) return [];
        try {
            var parts = token.split('.');
            if (parts.length < 2) return [];
            var payload = parts[1];
            payload = payload.replace(/-/g, '+').replace(/_/g, '/');
            while (payload.length % 4) payload += '=';
            var json = Ext.decode(window.atob(payload));
            var roles = [];
            if (json.role) {
                if (Ext.isArray(json.role)) roles = json.role;
                else roles = [json.role];
            } else if (json.roles) {
                roles = json.roles;
            }
            return roles;
        } catch(e){
            return [];
        }
    }
    ,
    getTenantId: function(){
        return this._tenantId || null;
    }
    ,
    getUserName: function(){
        return this._userName || null;
    }
};

