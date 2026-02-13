Ext.namespace('App.view.clients');

App.view.clients.ClientsGrid = Ext.extend(Ext.grid.GridPanel, {
    title: 'Clientes',
    width: 900,
    height: 450,
    initComponent: function(){
        var tenantId = (App.auth && App.auth.getTenantId) ? App.auth.getTenantId() : '';
        this.store = new App.store.ClientsStore({ tenantId: tenantId });
        var cm = new Ext.grid.ColumnModel([
            {header: 'Nome', dataIndex: 'Name', width: 300},
            {header: 'CPF/CNPJ', dataIndex: 'CpfCnpj', width: 160},
            {header: 'IE', dataIndex: 'InscricaoEstadual', width: 120},
            {header: 'Estado', dataIndex: 'State', width: 60},
            {header: 'Limite', dataIndex: 'CreditLimit', width: 80, renderer: Ext.util.Format.usMoney},
            {header: 'Ativo', dataIndex: 'IsActive', width: 60, renderer: function(v){ return v ? 'Sim' : 'Não'; }}
        ]);

        Ext.apply(this, {
            store: this.store,
            colModel: cm,
            tbar: [{
                text: 'Novo Cliente',
                handler: function(){ 
                    var win = new App.view.clients.ClientForm({ listeners: { saved: function(){ this.store.reload(); }, scope: this } });
                    win.show();
                }, scope: this
            }, {
                text: 'Editar Cliente',
                handler: function(){
                    var rec = this.getSelectionModel().getSelected();
                    if (!rec) { App.toast.info('Selecione um cliente.'); return; }
                    var win = new App.view.clients.ClientForm({ record: rec, listeners: { saved: function(){ this.store.reload(); }, scope: this } });
                    win.show();
                }, scope: this
            }, {
                text: 'Excluir (soft)',
                handler: function(){
                    var rec = this.getSelectionModel().getSelected();
                    if (!rec) { App.toast.info('Selecione um cliente.'); return; }
                    Ext.Msg.confirm('Confirmar','Deseja excluir (soft) este cliente?', function(btn){
                        if (btn !== 'yes') return;
                        Ext.Ajax.request({
                            url: App.api.baseUrl + '/Clients/' + rec.get('Id') + '/delete',
                            method: 'PATCH',
                            headers: { 'Authorization': 'Bearer ' + (App.auth.getAccessToken() || '') },
                            success: function(){ App.toast.success('Cliente excluído.'); this.store.reload(); }.bind(this),
                            failure: function(){ App.toast.error('Falha ao excluir.'); }
                        });
                    }, this);
                }, scope: this
            }, {
                text: 'Adicionar Compra',
                handler: function(){
                    var rec = this.getSelectionModel().getSelected();
                    if (!rec) { App.toast.info('Selecione um cliente.'); return; }
                    var win = new App.view.clients.PurchaseWindow({ clientId: rec.get('Id'), listeners: { saved: function(){ App.toast.success('Compra registrada.'); }, scope: this } });
                    win.show();
                }, scope: this
            }, {
                text: 'Resumo Crédito',
                handler: function(){
                    var rec = this.getSelectionModel().getSelected();
                    if (!rec) { App.toast.info('Selecione um cliente.'); return; }
                    var win = new App.view.clients.CreditWindow({ clientId: rec.get('Id') });
                    win.show();
                }, scope: this
            }, '-', {
                xtype: 'textfield',
                emptyText: 'Pesquisar nome/CPF',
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

        App.view.clients.ClientsGrid.superclass.initComponent.apply(this, arguments);
        this.store.load({params:{start:0, limit:25}});
    }
});

