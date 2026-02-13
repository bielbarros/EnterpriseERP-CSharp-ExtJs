Ext.namespace('App.store');

App.store.StockStore = function(config){
    config = config || {};
    App.store.StockStore.superclass.constructor.call(this, Ext.apply({
        proxy: new Ext.data.HttpProxy({
            url: '/api/v1/Stock/movements',
            method: 'GET'
        }),
        reader: new Ext.data.JsonReader({
            root: '',
            totalProperty: 'length'
        }, [
            {name: 'Id', mapping: 'id'},
            {name: 'ProductId', mapping: 'productId'},
            {name: 'CompanyId', mapping: 'companyId'},
            {name: 'Type', mapping: 'type'},
            {name: 'Quantity', mapping: 'quantity', type: 'float'},
            {name: 'OccurredAt', mapping: 'occurredAt'},
            {name: 'Reference', mapping: 'reference'},
            {name: 'Note', mapping: 'note'},
            {name: 'UserId', mapping: 'userId'}
        ]),
        remoteSort: false,
        autoLoad: false,
        pageSize: 100
    }, config));
};
Ext.extend(App.store.StockStore, Ext.data.Store);

