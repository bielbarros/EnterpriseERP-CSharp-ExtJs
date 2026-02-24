Ext.namespace('App.view');

// Use Ext.Viewport so the application occupies the full browser viewport and layouts work correctly.
App.view.MainViewport = Ext.extend(Ext.Viewport, {
    layout: 'border',
    initComponent: function(){
        this.items = [
            { region: 'north', xtype: 'toolbar', height: 56, border: false, margins: '0 0 0 0', items: [
                // logo + title
                { xtype: 'box', autoEl: { tag: 'div', html: '<div id=\"app-logo\" style=\"display:inline-flex;align-items:center;gap:8px\"><div style=\"width:36px;height:36px;background:#2f7fd2;color:white;display:flex;align-items:center;justify-content:center;border-radius:4px;font-weight:bold\">K</div><span style=\"font-weight:bold\">Kripton ERP</span></div>' } },
                ' ',
                // breadcrumbs placeholder (flexible)
                { xtype: 'tbtext', id: 'app-breadcrumbs', text: 'Dashboard', cls: 'app-breadcrumbs' },
                '->',
                // search
                { xtype: 'textfield', id: 'app-search', emptyText: 'Pesquisar (Enter)...', enableKeyEvents: true, width: 220, listeners: {
                    keypress: function(field, e){
                        if (e.getKey() == e.ENTER){
                            var q = field.getValue();
                            try {
                                // navigate to products and apply query if possible
                                App.main && App.main.loadModule && App.main.loadModule('products');
                                // try to find products grid and load with params
                                Ext.defer(function(){
                                    var grid = Ext.ComponentMgr.all.find(function(c){ return c && c.getStore && String(c.getStore().proxy.url).indexOf('/Products/tenant')>-1; });
                                    if (grid && grid.getStore) grid.getStore().load({ params: { query: q, start:0, limit:25 } });
                                }, 250);
                            } catch(e){ console.error(e); }
                        }
                    }
                }},
                // quick actions
                { xtype: 'splitbutton', text: '+', menu: [{ text: 'Novo Produto', handler: function(){ new App.view.products.ProductForm().show(); } }, { text: 'Nova Empresa', handler: function(){ new App.view.companies.CompanyForm().show(); } }] },
                // notifications badge
                { xtype: 'tbtext', id: 'app-notif', text: '<span style=\"background:#f00;color:#fff;padding:2px 6px;border-radius:12px\">0</span>', tooltip: 'Notificações' },
                // user menu
                { xtype: 'button', text: 'Usuário ▾', menu: [{ text: 'Perfil' }, { text: 'Sair', handler: function(){ /* basic logout */ App.auth && App.auth.logout && App.auth.logout(); window.location.reload(); } }] }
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
                        case 'orders':
                            mainPanel.add(new App.view.orders.OrdersGrid());
                            break;
                        case 'reports':
                            mainPanel.add(new App.view.ReportsPanel());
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
                    // update breadcrumbs in header
                    try {
                        var map = {
                            'dashboard': 'Dashboard',
                            'products': 'Produtos',
                            'companies': 'Empresas',
                            'users': 'Usuários',
                            'clients': 'Clientes',
                            'inventory': 'Estoque',
                            'finance': 'Financeiro'
                        };
                        var txt = map[name] || name;
                        var elb = Ext.get('app-breadcrumbs');
                        if (elb && elb.dom) elb.dom.innerText = txt;
                        // update user display if available
                        try {
                            var uname = App.auth && App.auth.getUserName ? App.auth.getUserName() : null;
                            var uel = Ext.get('app-user');
                            if (uel && uel.dom) uel.dom.innerText = uname ? uname : 'Usuário';
                        } catch(e){}
                    } catch(e){}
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

