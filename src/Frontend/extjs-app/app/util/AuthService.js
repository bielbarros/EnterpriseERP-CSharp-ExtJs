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
        me.api.request({
            url: '/auth/login',
            method: 'POST',
            jsonData: credentials,
            success: function(resp){
                var data = Ext.decode(resp.responseText);
                me.setAccessToken(data.accessToken);
                // assume refresh token set as HttpOnly cookie by backend
                cb && cb(true, data);
            },
            failure: function(resp){
                cb && cb(false, resp);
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
    }
};

