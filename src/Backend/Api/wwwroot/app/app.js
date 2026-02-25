Ext.onReady(function(){
    // Preserve existing namespace (don't overwrite)
    window.App = window.App || {};

    // Classic Ext3 flow: util classes are statically included before this file.
    // Instantiate using constructors (these util files use Ext.namespace + function constructors).
    App.api = new App.util.ApiService();
    App.auth = new App.util.AuthService(App.api);
    App.toast = new App.util.Toast();

    // Configure currency formatting to Brazilian Real globally
    try {
        if (Ext && Ext.util && Ext.util.Format) {
            Ext.util.Format.currencySign = 'R$ ';
            Ext.util.Format.currencyAtEnd = false;
            Ext.util.Format.currencyPrecision = 2;
            // override usMoney to use currency with R$
            Ext.util.Format.usMoney = function(v) {
                try { return Ext.util.Format.currency(v, Ext.util.Format.currencySign, Ext.util.Format.currencyPrecision); } catch(e) { return v; }
            };
        }
    } catch(e){ console.error('currency format init failed', e); }

    // Initialize global Ajax interceptor
    try { 
        App.api.initInterceptors(); 
        console.log('[APP] ApiService initialized');
    } catch(e) { console.error(e); }

    // Show login if not authenticated
    try {
        console.log('[APP] auth token present?', !!App.auth.getAccessToken());
        if (!App.auth.getAccessToken()){
            console.log('[APP] No token — showing LandingWindow');
            new App.view.LandingWindow().show();
        } else {
            console.log('[APP] Token present — creating MainViewport');
            new App.view.MainViewport();
        }
    } catch(e){
        console.error('UI init error', e);
    }
});

