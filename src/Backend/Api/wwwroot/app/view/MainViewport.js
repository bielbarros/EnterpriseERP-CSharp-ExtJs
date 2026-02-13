Ext.namespace('App.view');

App.view.MainViewport = Ext.extend(Ext.Panel, {
    layout: 'fit',
    initComponent: function(){
        this.items = [{
            xtype: 'panel',
            title: 'Kripton ERP',
            tbar: (function(){
                var items = [];
                items.push({ text: 'Produtos', handler: function(){ App.main.loadModule('products'); } });
                items.push({ text: 'Empresas', handler: function(){ App.main.loadModule('companies'); } });
                // Users module requires Admin role on backend; only show if user has Admin
                try {
                    var roles = App.auth && App.auth.getRoles ? App.auth.getRoles() : [];
                    if (roles.indexOf && roles.indexOf('Admin') !== -1) {
                        items.push({ text: 'Usuários', handler: function(){ App.main.loadModule('users'); } });
                    }
                } catch(e){}
                items.push({ text: 'Clientes', handler: function(){ App.main.loadModule('clients'); } });
                items.push({ text: 'Estoque', handler: function(){ App.main.loadModule('inventory'); } });
                items.push({ text: 'Financeiro', handler: function(){ App.main.loadModule('finance'); } });
                return items;
            })(),
            html: '<div id="main-content"></div>'
        }];
        App.view.MainViewport.superclass.initComponent.apply(this, arguments);
        // expose helper to load modules dynamically
        App.main = {
            loadModule: function(name){
                var target = Ext.get('main-content');
                if (!target) return;
                target.update(''); // clear
                switch(name){
                    case 'products':
                        new App.view.products.ProductsGrid().render('main-content');
                        break;
                    case 'companies':
                        new App.view.companies.CompaniesGrid().render('main-content');
                        break;
                    case 'users':
                        new App.view.users.UsersGrid().render('main-content');
                        break;
                    case 'clients':
                        new App.view.clients.ClientsGrid().render('main-content');
                        break;
                    case 'inventory':
                        new App.view.inventory.StockGrid().render('main-content');
                        break;
                    case 'finance':
                        new App.view.finance.AccountsReceivableGrid().render('main-content');
                        break;
                    default:
                        target.update('<h3>Módulo não implementado</h3>');
                }
            }
        };
        // default module
        this.on('render', function(){ App.main.loadModule('products'); }, this);
    }
});

