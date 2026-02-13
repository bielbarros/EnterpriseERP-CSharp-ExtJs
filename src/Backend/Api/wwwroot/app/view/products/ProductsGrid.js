Ext.namespace('App.view.products');

App.view.products.ProductsGrid = Ext.extend(Ext.grid.GridPanel, {
    title: 'Produtos',
    width: 800,
    height: 400,
    initComponent: function(){
        var tenantId = (App.auth && App.auth.getTenantId) ? App.auth.getTenantId() : '';
        this.store = new App.store.ProductsStore({ tenantId: tenantId });
        var cm = new Ext.grid.ColumnModel([
            {header: '', dataIndex: 'LogoUrl', width: 60, renderer: function(v){
                if (!v) return '';
                return '<img src="'+v+'" style="width:48px;height:32px;object-fit:cover;border-radius:4px" />';
            }},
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
            tbar: (function(){
                var roles = App.auth.getRoles() || [];
                var canChangePrice = (roles.indexOf && (roles.indexOf('Admin') !== -1 || roles.indexOf('PriceManager') !== -1));
                return [{
                text: 'Novo Produto',
                handler: function(){ 
                    var win = new App.view.products.ProductForm({ listeners: { saved: function(){ this.store.reload(); }, scope: this } });
                    win.show();
                }, scope: this
                }, {
                text: 'Editar Produto',
                handler: function(){
                    var rec = this.getSelectionModel().getSelected();
                    if (!rec) { App.toast.info('Selecione um produto.'); return; }
                    var win = new App.view.products.ProductForm({ record: rec, listeners: { saved: function(){ this.store.reload(); }, scope: this } });
                    win.show();
                }, scope: this
                }, {
                    text: 'Alterar Preço',
                    disabled: !canChangePrice,
                    handler: function(){
                        var rec = this.getSelectionModel().getSelected();
                        if (!rec) { App.toast.info('Selecione um produto.'); return; }
                        var win = new App.view.products.ChangePriceWindow({ productId: rec.get('Id'), listeners: { saved: function(){ this.store.reload(); }, scope: this } });
                        win.show();
                    }, scope: this
                }, {
                    text: 'Histórico de Preço',
                    handler: function(){
                        var rec = this.getSelectionModel().getSelected();
                        if (!rec) { App.toast.info('Selecione um produto.'); return; }
                        var win = new App.view.products.PriceHistoryWindow({ productId: rec.get('Id') });
                        win.show();
                    }, scope: this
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
                }];
            })(),
            bbar: new Ext.PagingToolbar({ store: this.store, pageSize: 25, displayInfo: true })
        });

        App.view.products.ProductsGrid.superclass.initComponent.apply(this, arguments);
        this.store.load({params:{start:0, limit:25}});
    }
});

