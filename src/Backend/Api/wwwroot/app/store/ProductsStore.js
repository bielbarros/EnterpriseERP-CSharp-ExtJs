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
            {name: 'Id', mapping: 'id'},
            {name: 'SKU', mapping: 'sku'},
            {name: 'Barcode', mapping: 'barcode'},
            {name: 'Name', mapping: 'name'},
            {name: 'Price', mapping: 'price', type: 'float'},
            {name: 'Cost', mapping: 'cost', type: 'float'},
            {name: 'MarginPercent', mapping: 'marginPercent', type: 'float'}
        ]),
        remoteSort: true,
        autoLoad: false,
        pageSize: 25
    }, config));
};
Ext.extend(App.store.ProductsStore, Ext.data.Store);

