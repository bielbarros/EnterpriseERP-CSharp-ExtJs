Ext.namespace('App.store');

App.store.UsersStore = function(config){
    config = config || {};
    App.store.UsersStore.superclass.constructor.call(this, Ext.apply({
        proxy: new Ext.data.HttpProxy({
            url: '/api/v1/Users/tenant/' + (config.tenantId || ''),
            method: 'GET'
        }),
        reader: new Ext.data.JsonReader({
            root: 'data',
            totalProperty: 'total'
        }, [
            {name: 'Id', mapping: 'id'},
            {name: 'Email', mapping: 'email'},
            {name: 'Name', mapping: 'name'},
            {name: 'IsActive', mapping: 'isActive', type: 'bool'},
            {name: 'Roles', mapping: 'roles'}
        ]),
        remoteSort: true,
        autoLoad: false,
        pageSize: 25
    }, config));
};
Ext.extend(App.store.UsersStore, Ext.data.Store);

