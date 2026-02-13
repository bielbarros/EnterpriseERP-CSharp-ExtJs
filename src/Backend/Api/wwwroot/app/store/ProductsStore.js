Ext.namespace('App.store');

App.store.ProductsStore = function(config){
    config = config || {};
    App.store.ProductsStore.superclass.constructor.call(this, Ext.apply({
        proxy: new Ext.data.HttpProxy({
            url: '/api/v1/Products/tenant/' + (config.tenantId || ''),
            method: 'GET'
        }),
        reader: new Ext.data.JsonReader({
            root: 'data',
            totalProperty: 'total'
        }, [
            {name: 'Id'},
            {name: 'SKU'},
            {name: 'Barcode'},
            {name: 'Name'},
            {name: 'Price', type: 'float'},
            {name: 'Cost', type: 'float'},
            {name: 'MarginPercent', type: 'float'}
        ]),
        remoteSort: true,
        autoLoad: false,
        pageSize: 25
    }, config));
};
Ext.extend(App.store.ProductsStore, Ext.data.Store);

