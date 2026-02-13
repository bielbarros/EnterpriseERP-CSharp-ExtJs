Ext.namespace('App.store');

App.store.ClientsStore = function(config){
    config = config || {};
    App.store.ClientsStore.superclass.constructor.call(this, Ext.apply({
        proxy: new Ext.data.HttpProxy({
            url: '/api/v1/Clients/tenant/' + (config.tenantId || ''),
            method: 'GET'
        }),
        reader: new Ext.data.JsonReader({
            root: 'data',
            totalProperty: 'total'
        }, [
            {name: 'Id', mapping: 'id'},
            {name: 'Name', mapping: 'name'},
            {name: 'CpfCnpj', mapping: 'cpfCnpj'},
            {name: 'InscricaoEstadual', mapping: 'inscricaoEstadual'},
            {name: 'State', mapping: 'state'},
            {name: 'CreditLimit', mapping: 'creditLimit', type: 'float'},
            {name: 'IsActive', mapping: 'isActive', type: 'bool'}
        ]),
        remoteSort: true,
        autoLoad: false,
        pageSize: 25
    }, config));
};
Ext.extend(App.store.ClientsStore, Ext.data.Store);

