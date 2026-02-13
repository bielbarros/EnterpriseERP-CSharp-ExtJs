Ext.namespace('App.view.users');

App.view.users.UsersGrid = Ext.extend(Ext.grid.GridPanel, {
    title: 'Usuários',
    width: 900,
    height: 450,
    initComponent: function(){
        var tenantId = (App.auth && App.auth.getTenantId) ? App.auth.getTenantId() : '';
        this.store = new App.store.UsersStore({ tenantId: tenantId });
        var cm = new Ext.grid.ColumnModel([
            {header: 'Email', dataIndex: 'Email', width: 250},
            {header: 'Nome', dataIndex: 'Name', width: 300},
            {header: 'Ativo', dataIndex: 'IsActive', width: 60, renderer: function(v){ return v ? 'Sim' : 'Não'; }},
            {header: 'Roles', dataIndex: 'Roles', width: 250, renderer: function(v){ return Ext.isArray(v) ? v.join(', ') : v; }}
        ]);

        Ext.apply(this, {
            store: this.store,
            colModel: cm,
            tbar: [{
                text: 'Novo Usuário',
                handler: function(){ 
                    var win = new App.view.users.UserForm({ listeners: { saved: function(){ this.store.reload(); }, scope: this } });
                    win.show();
                }, scope: this
            }, {
                text: 'Editar Usuário',
                handler: function(){
                    var rec = this.getSelectionModel().getSelected();
                    if (!rec) { App.toast.info('Selecione um usuário.'); return; }
                    var win = new App.view.users.UserForm({ record: rec, listeners: { saved: function(){ this.store.reload(); }, scope: this } });
                    win.show();
                }, scope: this
            }, '-', {
                xtype: 'textfield',
                emptyText: 'Pesquisar email/nome',
                listeners: {
                    specialkey: function(field, e){
                        if (e.getKey() == e.ENTER){
                            var v = field.getValue();
                            this.store.load({params:{query: v}});
                        }
                    },
                    scope: this
                }
            }],
            bbar: new Ext.PagingToolbar({ store: this.store, pageSize: 25, displayInfo: true })
        });

        App.view.users.UsersGrid.superclass.initComponent.apply(this, arguments);
        this.store.load({params:{start:0, limit:25}});
    }
});

