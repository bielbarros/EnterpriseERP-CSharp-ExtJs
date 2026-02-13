Ext.namespace('App.view');

App.view.LeftNavPanel = Ext.extend(Ext.Panel, {
    title: 'Navegação',
    width: 220,
    collapsible: true,
    split: true,
    bodyStyle: 'padding:6px',
    layout: 'anchor',
    initComponent: function(){
        var me = this;
        var roles = (App && App.auth && App.auth.getRoles) ? App.auth.getRoles() : [];

        var items = [];
        var makeBtn = function(text, module, hideWhenNoRole){
            return {
                xtype: 'button',
                text: text,
                cls: 'nav-btn',
                anchor: '100%',
                handler: function(){ App.main && App.main.loadModule && App.main.loadModule(module); }
            };
        };

        items.push(makeBtn('Produtos','products'));
        items.push(makeBtn('Empresas','companies'));
        if (roles.indexOf && roles.indexOf('Admin') !== -1){
            items.push(makeBtn('Usuários','users'));
        }
        items.push(makeBtn('Clientes','clients'));
        items.push(makeBtn('Estoque','inventory'));
        items.push(makeBtn('Financeiro','finance'));

        Ext.apply(this, {
            items: items
        });

        App.view.LeftNavPanel.superclass.initComponent.apply(this, arguments);
    }
});

