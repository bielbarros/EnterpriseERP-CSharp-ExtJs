Ext.namespace('App.view');

// Use Ext.Viewport so the application occupies the full browser viewport and layouts work correctly.
App.view.MainViewport = Ext.extend(Ext.Viewport, {
    layout: 'fit',
    initComponent: function(){
        this.items = [{
            xtype: 'panel',
            layout: 'fit',
            title: 'Kripton ERP',
            tbar: (function(){
                var items = [];
                items.push({ text: 'Produtos', handler: function(){ console.log('[UI] click Produtos'); App.main.loadModule('products'); } });
                items.push({ text: 'Empresas', handler: function(){ console.log('[UI] click Empresas'); App.main.loadModule('companies'); } });
                try {
                    var roles = App.auth && App.auth.getRoles ? App.auth.getRoles() : [];
                    if (roles.indexOf && roles.indexOf('Admin') !== -1) {
                        items.push({ text: 'Usuários', handler: function(){ App.main.loadModule('users'); } });
                    }
                } catch(e){}
                        items.push({ text: 'Clientes', handler: function(){ console.log('[UI] click Clientes'); App.main.loadModule('clients'); } });
                items.push({ text: 'Estoque', handler: function(){ console.log('[UI] click Estoque'); App.main.loadModule('inventory'); } });
                items.push({ text: 'Financeiro', handler: function(){ console.log('[UI] click Financeiro'); App.main.loadModule('finance'); } });
                return items;
            })(),
            items: [{
                xtype: 'panel',
                itemId: 'mainContent',
                id: 'app-mainContent',
                layout: 'fit',
                border: false
            }]
        }];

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
                    console.log('[App.main] module added and layout done:', name);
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

        this.on('afterrender', function(){ App.main.loadModule('products'); }, this);
    }
});

