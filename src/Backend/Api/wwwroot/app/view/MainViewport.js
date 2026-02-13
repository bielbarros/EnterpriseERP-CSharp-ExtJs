Ext.namespace('App.view');

// Use Ext.Viewport so the application occupies the full browser viewport and layouts work correctly.
App.view.MainViewport = Ext.extend(Ext.Viewport, {
    layout: 'border',
    initComponent: function(){
        this.items = [
            { region: 'north', xtype: 'toolbar', height: 48, border: false, margins: '0 0 0 0', items: [
                { xtype: 'box', autoEl: { tag: 'div', html: '<b>Kripton ERP</b>' } },
                '->',
                { xtype: 'box', autoEl: { tag: 'div', html: '<span id=\"app-user\">Usuário</span>' } }
            ] },
            new App.view.LeftNavPanel({ region: 'west', split: true, collapsible: false, width: 220, margins: '0 0 0 0' }),
            { region: 'center', xtype: 'panel', itemId: 'mainContent', id: 'app-mainContent', layout: 'fit', border: false, margins: '0 0 0 0' }
        ];

        App.view.MainViewport.superclass.initComponent.apply(this, arguments);

        // expose helper to load modules dynamically into the mainContent panel
        App.main = {
            loadModule: function(name){
                console.log('[App.main] loadModule requested:', name);
                var mainPanel = Ext.getCmp('app-mainContent') || null;
                if (!mainPanel) {
                    var vp = Ext.ComponentQuery ? Ext.ComponentQuery.query('viewport')[0] : Ext.getCmp('ext-viewport') || null;
                    try {
                        if (vp) {
                            var child = vp.items && vp.items.get(0);
                            mainPanel = child && child.getComponent ? child.getComponent('mainContent') : null;
                        }
                    } catch(e){}
                }
                try {
                    if (vp) {
                        // the first child panel contains the mainContent
                        var child = vp.items && vp.items.get(0);
                        mainPanel = child && child.getComponent ? child.getComponent('mainContent') : null;
                    }
                } catch(e){}
                if (!mainPanel){
                    // fallback: try old main-content div
                    var target = Ext.get('main-content');
                    if (target){
                        target.update('');
                    }
                }
                    if (mainPanel) {
                    console.log('[App.main] mainPanel found, clearing and adding module:', name);
                    mainPanel.removeAll(true);
                    switch(name){
                        case 'dashboard':
                            mainPanel.add(new App.view.DashboardPanel());
                            break;
                        case 'products':
                            var comp = App.products && App.products.createProductsModule ? App.products.createProductsModule() : new App.view.products.ProductsGrid();
                            // if factory returned a grid already rendered, ensure we add proper component
                            if (comp && comp.rendered) {
                                mainPanel.add(comp);
                            } else if (comp instanceof Ext.Component) {
                                mainPanel.add(comp);
                            }
                            break;
                        case 'companies':
                            mainPanel.add(new App.view.companies.CompaniesGrid());
                            break;
                        case 'users':
                            mainPanel.add(new App.view.users.UsersGrid());
                            break;
                        case 'clients':
                            mainPanel.add(new App.view.clients.ClientsGrid());
                            break;
                        case 'inventory':
                            mainPanel.add(new App.view.inventory.StockGrid());
                            break;
                        case 'finance':
                            mainPanel.add(new App.view.finance.AccountsReceivableGrid());
                            break;
                        default:
                            mainPanel.update('<h3>Módulo não implementado</h3>');
                    }
                    mainPanel.doLayout();
                    try {
                        var el = mainPanel.getEl && mainPanel.getEl() ? mainPanel.getEl().dom : null;
                        console.log('[App.main] module added and layout done:', name, 'mainPanel el present?', !!el);
                        if (el) {
                            console.log('[App.main] mainPanel size:', el.offsetWidth + 'x' + el.offsetHeight);
                            // first 300 chars of innerHTML to inspect DOM
                            console.log('[App.main] mainPanel innerHTML sample:', (el.innerHTML||'').slice(0,300));
                        }
                    } catch(e){ console.error('[App.main] post-layout probe error', e); }
                } else {
                    console.warn('[App.main] mainPanel NOT found, using fallback', name);
                    // fallback behavior for legacy rendering into #main-content
                    var target = Ext.get('main-content');
                    if (target){
                        target.update('<h3>Módulo não implementado / container não encontrado</h3>');
                    }
                }
            }
        };

        this.on('afterrender', function(){ App.main.loadModule('dashboard'); }, this);
    }
});

