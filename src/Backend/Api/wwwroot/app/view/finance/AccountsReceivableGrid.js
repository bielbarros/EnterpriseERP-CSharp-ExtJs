Ext.namespace('App.view.finance');

App.view.finance.AccountsReceivableGrid = Ext.extend(Ext.grid.GridPanel, {
    title: 'Contas a Receber',
    width: 900,
    height: 450,
    initComponent: function(){
        var companyId = (App.auth && App.auth.getTenantId) ? App.auth.getTenantId() : '';
        this.store = new App.store.AccountsReceivableStore({ companyId: companyId });
        var cm = new Ext.grid.ColumnModel([
            {header: 'ID', dataIndex: 'Id', width: 120},
            {header: 'Pedido', dataIndex: 'OrderId', width: 180},
            {header: 'Valor', dataIndex: 'Amount', width: 120, renderer: Ext.util.Format.usMoney},
            {header: 'Restante', dataIndex: 'RemainingAmount', width: 120, renderer: Ext.util.Format.usMoney},
            {header: 'Status', dataIndex: 'Status', width: 120}
        ]);

        Ext.apply(this, {
            store: this.store,
            colModel: cm,
            tbar: [{
                text: 'Receber',
                handler: function(){
                    var rec = this.getSelectionModel().getSelected();
                    if (!rec) { App.toast.info('Selecione uma conta.'); return; }
                    var win = new App.view.finance.PaymentWindow({ arId: rec.get('Id'), remaining: rec.get('RemainingAmount'), listeners: { paid: function(){ this.store.reload(); }, scope: this } });
                    win.show();
                }, scope: this
            }, '-', {
                xtype: 'textfield',
                emptyText: 'Filtrar por pedido',
                listeners: {
                    specialkey: function(field, e){
                        if (e.getKey() == e.ENTER){
                            var v = field.getValue();
                            this.store.load({params:{orderId: v}});
                        }
                    },
                    scope: this
                }
            }],
            bbar: new Ext.PagingToolbar({ store: this.store, pageSize: 50, displayInfo: true })
        });

        App.view.finance.AccountsReceivableGrid.superclass.initComponent.apply(this, arguments);
        this.store.load();
    }
});

