Ext.namespace('App.store');

App.store.AccountsReceivableStore = function(config){
    config = config || {};
    App.store.AccountsReceivableStore.superclass.constructor.call(this, Ext.apply({
        proxy: new Ext.data.HttpProxy({
            url: '/api/v1/Finance/accounts/company/' + (config.companyId || ''),
            method: 'GET'
        }),
        reader: new Ext.data.JsonReader({
            root: 'data',
            totalProperty: 'total'
        }, [
            {name: 'Id', mapping: 'id'},
            {name: 'OrderId', mapping: 'orderId'},
            {name: 'Amount', mapping: 'amount', type: 'float'},
            {name: 'RemainingAmount', mapping: 'remainingAmount', type: 'float'},
            {name: 'Status', mapping: 'status'}
        ]),
        remoteSort: false,
        autoLoad: false,
        pageSize: 50
    }, config));
};
Ext.extend(App.store.AccountsReceivableStore, Ext.data.Store);

