Ext.namespace('App.view');

App.view.LeftNavPanel = Ext.extend(Ext.Panel, {
    title: 'Navegação',
    width: 220,
    collapsible: false,
    split: true,
    bodyStyle: 'padding:8px;background:#f7fbff',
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

        // main navigation (ordered)
        items.push(makeBtn('Dashboard','dashboard'));
        items.push(makeBtn('Produtos','products'));
        items.push(makeBtn('Empresas','companies'));
        items.push(makeBtn('Clientes','clients'));
        items.push(makeBtn('Pedidos','orders'));
        items.push(makeBtn('Estoque','inventory'));
        items.push(makeBtn('Financeiro','finance'));
        if (roles.indexOf && roles.indexOf('Admin') !== -1){
            items.push(makeBtn('Usuários','users'));
        }
        items.push(makeBtn('Relatórios','reports'));
        // settings only for admins
        if (roles.indexOf && roles.indexOf('Admin') !== -1){
            items.push(makeBtn('Configurações','settings'));
        }

        Ext.apply(this, {
            items: items,
            defaults: { xtype: 'button', anchor: '100%', style: 'text-align:left; margin-bottom:6px' },
            autoScroll: true
        });

        App.view.LeftNavPanel.superclass.initComponent.apply(this, arguments);
    }
});

