Ext.onReady(function(){
    // Global Ajax defaults
    App = {};
    App.api = new App.util.ApiService();
    App.auth = new App.util.AuthService(App.api);
    App.toast = new App.util.Toast();

    // Initialize global Ajax interceptor
    App.api.initInterceptors();

    // Show login if not authenticated
    if (!App.auth.getAccessToken()){
        new App.view.LoginWindow().show();
    } else {
        new App.view.MainViewport().render(document.body);
    }
});

