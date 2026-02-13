Ext.namespace('App.store');

App.store.CompaniesStore = function(config){
    config = config || {};
    App.store.CompaniesStore.superclass.constructor.call(this, Ext.apply({
        proxy: new Ext.data.HttpProxy({
            url: '/api/v1/Companies/tenant/' + (config.tenantId || ''),
            method: 'GET'
        }),
        reader: new Ext.data.JsonReader({
            root: 'data',
            totalProperty: 'total'
        }, [
            {name: 'Id', mapping: 'id'},
            {name: 'Name', mapping: 'name'},
            {name: 'Cnpj', mapping: 'cnpj'},
            {name: 'LogoUrl', mapping: 'logoUrl'},
            {name: 'IsActive', mapping: 'isActive', type: 'bool'}
        ]),
        remoteSort: true,
        autoLoad: false,
        pageSize: 25
    }, config));
};
Ext.extend(App.store.CompaniesStore, Ext.data.Store);

