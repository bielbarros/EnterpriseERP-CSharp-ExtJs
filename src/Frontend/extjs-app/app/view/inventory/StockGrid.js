Ext.namespace('App.view.inventory');

App.view.inventory.StockGrid = Ext.extend(Ext.grid.GridPanel, {
    title: 'Movimentos de Estoque',
    width: 1000,
    height: 500,
    initComponent: function(){
        var tenantId = '';
        this.store = new App.store.StockStore();
        var cm = new Ext.grid.ColumnModel([
            {header: 'Data', dataIndex: 'OccurredAt', width: 140},
            {header: 'Tipo', dataIndex: 'Type', width: 100},
            {header: 'Produto', dataIndex: 'ProductId', width: 250, renderer: function(v){ return v; }},
            {header: 'Empresa', dataIndex: 'CompanyId', width: 200, renderer: function(v){ return v; }},
            {header: 'Quantidade', dataIndex: 'Quantity', width: 100},
            {header: 'Referência', dataIndex: 'Reference', width: 150},
            {header: 'Observação', dataIndex: 'Note', width: 200}
        ]);

        Ext.apply(this, {
            store: this.store,
            colModel: cm,
            tbar: [{
                text: 'Novo Movimento',
                handler: function(){
                    var win = new App.view.inventory.MovementForm({ listeners: { saved: function(){ this.store.reload(); }, scope: this } });
                    win.show();
                }, scope: this
            }, '-', {
                xtype: 'combo',
                fieldLabel: 'Produto',
                id: 'invProductFilter',
                width: 300,
                store: new App.store.ProductsStore({ tenantId: tenantId }),
                displayField: 'Name',
                valueField: 'Id',
                mode: 'remote',
                triggerAction: 'all',
                emptyText: 'Filtrar por produto...'
            }, {
                xtype: 'combo',
                fieldLabel: 'Empresa',
                id: 'invCompanyFilter',
                width: 240,
                store: new App.store.CompaniesStore({ tenantId: tenantId }),
                displayField: 'Name',
                valueField: 'Id',
                mode: 'remote',
                triggerAction: 'all',
                emptyText: 'Filtrar por empresa...'
            }, {
                text: 'Buscar',
                handler: function(){
                    var pid = Ext.getCmp('invProductFilter').getValue();
                    var cid = Ext.getCmp('invCompanyFilter').getValue();
                    this.store.load({params:{productId: pid, companyId: cid}});
                }, scope: this
            }, {
                text: 'Saldo',
                handler: function(){
                    var pid = Ext.getCmp('invProductFilter').getValue();
                    var cid = Ext.getCmp('invCompanyFilter').getValue();
                    if (!pid || !cid){ App.toast.info('Selecione produto e empresa para ver saldo.'); return; }
                    Ext.Ajax.request({
                        url: App.api.baseUrl + '/Stock/products/' + pid + '/company/' + cid + '/balance',
                        method: 'GET',
                        headers: { 'Authorization': 'Bearer ' + (App.auth.getAccessToken() || '') },
                        success: function(resp){
                            var d = Ext.decode(resp.responseText || '{}');
                            App.toast.info('Saldo atual: ' + Ext.util.Format.usMoney(d.balance || 0));
                        },
                        failure: function(){ App.toast.error('Falha ao obter saldo.'); }
                    });
                }
            }],
            bbar: new Ext.PagingToolbar({ store: this.store, pageSize: 100, displayInfo: true })
        });

        App.view.inventory.StockGrid.superclass.initComponent.apply(this, arguments);
    }
});

