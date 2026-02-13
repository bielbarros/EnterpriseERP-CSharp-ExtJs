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
            {name: 'Id'},
            {name: 'Email'},
            {name: 'Name'},
            {name: 'IsActive', type: 'bool'},
            {name: 'Roles'}
        ]),
        remoteSort: true,
        autoLoad: false,
        pageSize: 25
    }, config));
};
Ext.extend(App.store.UsersStore, Ext.data.Store);

