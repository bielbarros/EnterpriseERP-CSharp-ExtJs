Ext.namespace('App.util');

App.util.ApiService = function(config){
    config = config || {};
    this.baseUrl = config.baseUrl || '/api/v1';
    // default headers
    Ext.apply(this, {
        defaultHeaders: {
            'Content-Type': 'application/json'
        }
    });
};

App.util.ApiService.prototype = {
    initInterceptors: function(){
        var me = this;
        Ext.Ajax.defaultHeaders = this.defaultHeaders;
        Ext.Ajax.withCredentials = true; // ensure cookies (refresh token) sent

        // Attach Authorization header before request
        Ext.Ajax.on('beforerequest', function(conn, options){
            var token = App.auth && App.auth.getAccessToken && App.auth.getAccessToken();
            if (token){
                options.headers = options.headers || {};
                options.headers['Authorization'] = 'Bearer ' + token;
            }
        });

        // Global handler for 401 -> try refresh once then redirect to login
        Ext.Ajax.on('requestexception', function(conn, response, options){
            if (response.status === 401){
                // attempt refresh
                App.auth.attemptRefresh(function(success){
                    if (success){
                        // retry original request once
                        options.headers = options.headers || {};
                        var token = App.auth.getAccessToken();
                        if (token) options.headers['Authorization'] = 'Bearer ' + token;
                        Ext.Ajax.request(options);
                    } else {
                        App.toast.error('Sessão expirada. Faça login novamente.');
                        window.location.reload(); // simple redirect to login flow
                    }
                });
            } else {
                var msg = 'Erro de comunicação: ' + response.status;
                App.toast.error(msg);
            }
        });
    },

    request: function(options){
        options = options || {};
        options.url = (options.url.indexOf('http') === 0) ? options.url : (this.baseUrl + options.url);
        if (options.jsonData || options.params) {
            options.headers = options.headers || {};
            options.headers['Content-Type'] = 'application/json';
        }
        return Ext.Ajax.request(options);
    }
};

