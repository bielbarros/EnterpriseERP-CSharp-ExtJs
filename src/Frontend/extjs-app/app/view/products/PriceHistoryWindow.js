Ext.namespace('App.view.products');

App.view.products.PriceHistoryWindow = Ext.extend(Ext.Window, {
    title: 'Histórico de Preços',
    width: 700,
    height: 400,
    modal: true,
    initComponent: function(){
        var me = this;
        this.store = new Ext.data.JsonStore({
            url: '/api/v1/Products/' + (this.productId || '') + '/price-history',
            root: '',
            fields: ['Id','ProductId','OldPrice','NewPrice','OldCost','NewCost','ChangedByUserId','ChangedAt','Reason']
        });

        this.grid = new Ext.grid.GridPanel({
            store: this.store,
            columns: [
                {header:'Data', dataIndex:'ChangedAt', renderer: function(v){ return v; }},
                {header:'Antigo', dataIndex:'OldPrice', renderer: Ext.util.Format.usMoney},
                {header:'Novo', dataIndex:'NewPrice', renderer: Ext.util.Format.usMoney},
                {header:'Motivo', dataIndex:'Reason'}
            ],
            viewConfig: {forceFit:true}
        });

        Ext.apply(this, { items: [this.grid], buttons: [{text:'Fechar', handler:function(){ me.close(); }}] });
        App.view.products.PriceHistoryWindow.superclass.initComponent.apply(this, arguments);
        this.on('show', function(){ this.store.reload(); }, this);
    }
});

