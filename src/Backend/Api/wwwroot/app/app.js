Ext.onReady(function(){
    // Preserve existing namespace (don't overwrite)
    window.App = window.App || {};

    // Classic Ext3 flow: util classes are statically included before this file.
    // Instantiate using constructors (these util files use Ext.namespace + function constructors).
    App.api = new App.util.ApiService();
    App.auth = new App.util.AuthService(App.api);
    App.toast = new App.util.Toast();

    // Initialize global Ajax interceptor
    try { App.api.initInterceptors(); } catch(e) { console.error(e); }

    // Show login if not authenticated
    try {
        if (!App.auth.getAccessToken()){
            // show landing window with tabs for login / register
            new App.view.LandingWindow().show();
        } else {
            new App.view.MainViewport().render(document.body);
        }
    } catch(e){
        console.error('UI init error', e);
    }
});

