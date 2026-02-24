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

        // Companies combo for selecting company context
        var companiesStore = new App.store.CompaniesStore({ tenantId: (App.auth && App.auth.getTenantId) ? App.auth.getTenantId() : '' });

        var companyCombo = new Ext.form.ComboBox({
            fieldLabel: 'Empresa',
            store: companiesStore,
            displayField: 'Name',
            valueField: 'Id',
            mode: 'remote',
            triggerAction: 'all',
            forceSelection: true,
            editable: false,
            width: 260,
            emptyText: 'Selecione uma empresa...',
            listeners: {
                select: function(cb, rec){
                    var companyId = cb.getValue();
                    this.store.load({ params: { companyId: companyId, start:0, limit:50 } });
                },
                scope: this
            },
            scope: this
        });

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
            }, '-', companyCombo, '-', {
                xtype: 'tbtext',
                id: 'ar-total',
                text: 'Total: R$ 0.00'
            }, '->', {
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

        // load companies into combo and select first, then load AR store
        try {
            companiesStore.load({
                callback: function(records){
                    try {
                        if (records && records.length > 0){
                            var first = records[0];
                            companyCombo.setValue(first.get('Id'));
                            // trigger load for selected company
                            this.store.load({ params: { companyId: first.get('Id'), start:0, limit:50 } });
                        } else {
                            // no companies, just load without companyId
                            this.store.load();
                        }
                    } catch(e){ console.error(e); this.store.load(); }
                },
                scope: this
            });
        } catch(e){ console.error(e); this.store.load(); }

        // update total badge on load
        try {
            this.store.on('load', function(st, records){
                var total = 0;
                Ext.each(records, function(r){
                    total += parseFloat(r.get('RemainingAmount') || 0);
                });
                var el = Ext.get('ar-total');
                if (el && el.dom) el.dom.innerHTML = 'Total: ' + (Ext.util.Format ? Ext.util.Format.usMoney(total) : total);
            });
        } catch(e){}
    }
});

