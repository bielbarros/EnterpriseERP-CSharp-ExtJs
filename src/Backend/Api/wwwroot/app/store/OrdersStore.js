Ext.namespace('App.store');

App.store.OrdersStore = function(config){
    config = config || {};
    App.store.OrdersStore.superclass.constructor.call(this, Ext.apply({
        proxy: new Ext.data.HttpProxy({
            url: '/api/v1/Orders/tenant/' + (config.tenantId || ''),
            method: 'GET'
        }),
        reader: new Ext.data.JsonReader({
            root: 'data',
            totalProperty: 'total'
        }, [
            {name: 'Id', mapping: 'id'},
            {name: 'TenantId', mapping: 'tenantId'},
            {name: 'OrderNumber', mapping: 'orderNumber'},
            {name: 'ClientId', mapping: 'clientId'},
            {name: 'ClientName', mapping: 'clientName'},
            {name: 'ItemsCount', mapping: 'itemsCount', type: 'int'},
            {name: 'TotalAmount', mapping: 'totalAmount', type: 'float'},
            {name: 'Status', mapping: 'status'},
            {name: 'CreatedAt', mapping: 'createdAt'}
        ]),
        remoteSort: true,
        autoLoad: false,
        pageSize: 25
    }, config));
};
Ext.extend(App.store.OrdersStore, Ext.data.Store);

