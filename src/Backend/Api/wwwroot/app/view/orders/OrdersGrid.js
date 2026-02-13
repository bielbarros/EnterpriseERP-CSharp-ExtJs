Ext.namespace('App.view.orders');

App.view.orders.OrdersGrid = Ext.extend(Ext.grid.GridPanel, {
    title: 'Pedidos',
    layout: 'fit',
    initComponent: function(){
        var tenantId = (App.auth && App.auth.getTenantId) ? App.auth.getTenantId() : '';
        this.store = new App.store.OrdersStore({ tenantId: tenantId });

        var cm = new Ext.grid.ColumnModel([
            {header: 'Pedido', dataIndex: 'OrderNumber', width: 120},
            {header: 'Cliente', dataIndex: 'ClientName', width: 220},
            {header: 'Itens', dataIndex: 'ItemsCount', width: 60},
            {header: 'Total', dataIndex: 'TotalAmount', width: 100, renderer: Ext.util.Format.usMoney},
            {header: 'Status', dataIndex: 'Status', width: 100},
            {header: 'Criado em', dataIndex: 'CreatedAt', width: 140}
        ]);

        Ext.apply(this, {
            store: this.store,
            colModel: cm,
            viewConfig: { forceFit: true, deferEmptyText:false, emptyText: 'Nenhum pedido encontrado' },
            tbar: [{
                text: 'Novo Pedido',
                handler: function(){ var w = new App.view.orders.OrderForm({ listeners: { saved: function(){ this.store.reload(); }, scope: this } }); w.show(); }.createDelegate(this)
            }, {
                text: 'Detalhes',
                handler: function(){
                    var rec = this.getSelectionModel().getSelected();
                    if (!rec){ App.toast.info('Selecione um pedido'); return; }
                    var w = new App.view.orders.OrderDetails({ orderId: rec.get('Id') });
                    w.show();
                }, scope: this
            }, '-', {
                xtype: 'textfield',
                emptyText: 'Pesquisar pedido/cliente',
                listeners: {
                    specialkey: function(field, e){
                        if (e.getKey() == e.ENTER){
                            var v = field.getValue();
                            this.store.load({params:{query: v}});
                        }
                    },
                    scope: this
                }
            }],
            bbar: new Ext.PagingToolbar({ store: this.store, pageSize: 25, displayInfo: true })
        });

        App.view.orders.OrdersGrid.superclass.initComponent.apply(this, arguments);

        this.on('afterrender', function(){
            try { this.store.load({ params:{ start:0, limit:25 } }); } catch(e){}
        }, this);
    }
});

