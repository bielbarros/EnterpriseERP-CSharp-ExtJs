Ext.namespace('App.view.products');

App.view.products.ProductsGrid = Ext.extend(Ext.grid.GridPanel, {
    title: 'Produtos',
    width: 800,
    height: 400,
    initComponent: function(){
        var tenantId = ''; // TODO: obter tenant do contexto
        this.store = new App.store.ProductsStore({ tenantId: tenantId });
        var cm = new Ext.grid.ColumnModel([
            {header: 'SKU', dataIndex: 'SKU', width: 100},
            {header: 'Código de Barras', dataIndex: 'Barcode', width: 120},
            {header: 'Nome', dataIndex: 'Name', width: 200},
            {header: 'Preço', dataIndex: 'Price', width: 80, renderer: Ext.util.Format.usMoney},
            {header: 'Custo', dataIndex: 'Cost', width: 80, renderer: Ext.util.Format.usMoney},
            {header: 'Margem %', dataIndex: 'MarginPercent', width: 80}
        ]);

        Ext.apply(this, {
            store: this.store,
            colModel: cm,
            tbar: [{
                text: 'Novo Produto',
                handler: function(){ App.toast.info('Implementar formulário'); }
            }, '-', {
                xtype: 'textfield',
                emptyText: 'Pesquisar SKU/Nome',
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

        App.view.products.ProductsGrid.superclass.initComponent.apply(this, arguments);
        this.store.load({params:{start:0, limit:25}});
    }
});

