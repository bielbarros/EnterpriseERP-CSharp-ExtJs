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
            {name: 'Id'},
            {name: 'OrderId'},
            {name: 'Amount', type: 'float'},
            {name: 'RemainingAmount', type: 'float'},
            {name: 'Status'}
        ]),
        remoteSort: false,
        autoLoad: false,
        pageSize: 50
    }, config));
};
Ext.extend(App.store.AccountsReceivableStore, Ext.data.Store);

