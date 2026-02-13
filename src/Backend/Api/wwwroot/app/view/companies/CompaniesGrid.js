Ext.namespace('App.view.companies');

App.view.companies.CompaniesGrid = Ext.extend(Ext.grid.GridPanel, {
    title: 'Empresas',
    width: 900,
    height: 450,
    initComponent: function(){
        var tenantId = (App.auth && App.auth.getTenantId) ? App.auth.getTenantId() : '';
        this.store = new App.store.CompaniesStore({ tenantId: tenantId });
        var cm = new Ext.grid.ColumnModel([
            {header: '', dataIndex: 'LogoUrl', width: 60, renderer: function(v){
                if (!v) return '';
                return '<img src="'+v+'" style="width:48px;height:32px;object-fit:cover;border-radius:4px" />';
            }},
            {header: 'Nome', dataIndex: 'Name', width: 300},
            {header: 'CNPJ', dataIndex: 'Cnpj', width: 160},
            {header: 'Ativa', dataIndex: 'IsActive', width: 60, renderer: function(v){ return v ? 'Sim' : 'Não'; }}
        ]);

        Ext.apply(this, {
            store: this.store,
            colModel: cm,
            tbar: [{
                text: 'Nova Empresa',
                handler: function(){ 
                    var win = new App.view.companies.CompanyForm({ listeners: { saved: function(){ this.store.reload(); }, scope: this } });
                    win.show();
                }, scope: this
            }, {
                text: 'Editar Empresa',
                handler: function(){
                    var rec = this.getSelectionModel().getSelected();
                    if (!rec) { App.toast.info('Selecione uma empresa.'); return; }
                    var win = new App.view.companies.CompanyForm({ record: rec, listeners: { saved: function(){ this.store.reload(); }, scope: this } });
                    win.show();
                }, scope: this
            }, {
                text: 'Ativar/Desativar',
                handler: function(){
                    var rec = this.getSelectionModel().getSelected();
                    if (!rec) { App.toast.info('Selecione uma empresa.'); return; }
                    var id = rec.get('Id');
                    var newStatus = !rec.get('IsActive');
                    Ext.Ajax.request({
                        url: App.api.baseUrl + '/Companies/' + id + '/status?active=' + newStatus,
                        method: 'PATCH',
                        headers: { 'Authorization': 'Bearer ' + (App.auth.getAccessToken() || '') },
                        success: function(){ App.toast.success('Status atualizado.'); rec.set('IsActive', newStatus); },
                        failure: function(){ App.toast.error('Falha ao atualizar status.'); }
                    });
                }, scope: this
            }, '-', {
                xtype: 'textfield',
                emptyText: 'Pesquisar nome/CNPJ',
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

        App.view.companies.CompaniesGrid.superclass.initComponent.apply(this, arguments);
        this.store.load({params:{start:0, limit:25}});
    }
});

