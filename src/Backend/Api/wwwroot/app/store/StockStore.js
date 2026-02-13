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
            {name: 'Id'},
            {name: 'ProductId'},
            {name: 'CompanyId'},
            {name: 'Type'},
            {name: 'Quantity', type: 'float'},
            {name: 'OccurredAt'},
            {name: 'Reference'},
            {name: 'Note'},
            {name: 'UserId'}
        ]),
        remoteSort: false,
        autoLoad: false,
        pageSize: 100
    }, config));
};
Ext.extend(App.store.StockStore, Ext.data.Store);

