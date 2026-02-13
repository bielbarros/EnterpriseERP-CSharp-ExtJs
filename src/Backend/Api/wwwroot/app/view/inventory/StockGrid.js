Ext.namespace('App.view.inventory');

App.view.inventory.StockGrid = Ext.extend(Ext.grid.GridPanel, {
    title: 'Movimentos de Estoque',
    width: 1000,
    height: 500,
    initComponent: function(){
        var tenantId = (App.auth && App.auth.getTenantId) ? App.auth.getTenantId() : '';
        this.store = new App.store.StockStore({ tenantId: tenantId });
        // preload product/company stores to resolve names in renderer
        this.productStore = new App.store.ProductsStore({ tenantId: tenantId });
        this.companyStore = new App.store.CompaniesStore({ tenantId: tenantId });
        var cm = new Ext.grid.ColumnModel([
            {header: 'Data', dataIndex: 'OccurredAt', width: 140},
            {header: 'Tipo', dataIndex: 'Type', width: 100},
            {header: 'Produto', dataIndex: 'ProductId', width: 250, renderer: (function(ps){
                return function(v){
                    if (!v) return '';
                    var rec = ps.getById ? ps.getById(v) : ps.findRecord('Id', v);
                    if (rec) return rec.get('Name');
                    return v;
                };
            })(this.productStore)},
            {header: 'Empresa', dataIndex: 'CompanyId', width: 200, renderer: (function(cs){
                return function(v){
                    if (!v) return '';
                    var rec = cs.getById ? cs.getById(v) : cs.findRecord('Id', v);
                    if (rec) return rec.get('Name');
                    return v;
                };
            })(this.companyStore)},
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
            }, {
                text: 'Exportar CSV',
                handler: function(){
                    var records = this.store.getRange();
                    if (!records || records.length === 0){ App.toast.info('Nenhum movimento para exportar.'); return; }
                    var cols = ['OccurredAt','Type','ProductId','CompanyId','Quantity','Reference','Note'];
                    var header = ['Data','Tipo','Produto','Empresa','Quantidade','Referência','Observação'];
                    var lines = [];
                    lines.push(header.join(','));
                    Ext.each(records, function(rec){
                        var prodName = '';
                        var compName = '';
                        var pid = rec.get('ProductId');
                        var cid = rec.get('CompanyId');
                        var pRec = this.productStore.getById ? this.productStore.getById(pid) : this.productStore.findRecord('Id', pid);
                        if (pRec) prodName = pRec.get('Name');
                        var cRec = this.companyStore.getById ? this.companyStore.getById(cid) : this.companyStore.findRecord('Id', cid);
                        if (cRec) compName = cRec.get('Name');
                        var row = [
                            '"' + (rec.get('OccurredAt') || '') + '"',
                            '"' + (rec.get('Type') || '') + '"',
                            '"' + (prodName || pid) + '"',
                            '"' + (compName || cid) + '"',
                            (rec.get('Quantity') || 0),
                            '"' + (rec.get('Reference') || '') + '"',
                            '"' + (rec.get('Note') || '') + '"'
                        ];
                        lines.push(row.join(','));
                    }, this);
                    var csv = lines.join('\\n');
                    var blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
                    var url = URL.createObjectURL(blob);
                    var a = document.createElement('a');
                    a.href = url;
                    a.download = 'stock_movements.csv';
                    document.body.appendChild(a);
                    a.click();
                    setTimeout(function(){ URL.revokeObjectURL(url); if (a.parentNode) a.parentNode.removeChild(a); }, 1000);
                }, scope: this
            }],
            bbar: new Ext.PagingToolbar({ store: this.store, pageSize: 100, displayInfo: true })
        });

        App.view.inventory.StockGrid.superclass.initComponent.apply(this, arguments);
    }
});

