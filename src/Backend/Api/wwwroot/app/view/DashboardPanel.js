Ext.namespace('App.view');

App.view.DashboardPanel = Ext.extend(Ext.Panel, {
    title: 'Dashboard',
    layout: 'border',
    initComponent: function(){
        var me = this;

        // KPI strip (north) - styled cards
        this.kpis = new Ext.Panel({
            region: 'north',
            height: 100,
            bodyStyle: 'padding:12px',
            html: [
                '<div class="kpi-row">',
                '  <div class="kpi-card"><div class="kpi-value" id="kpi-products">0</div><div class="kpi-label">Produtos</div></div>',
                '  <div class="kpi-card"><div class="kpi-value" id="kpi-clients">0</div><div class="kpi-label">Clientes</div></div>',
                '  <div class="kpi-card"><div class="kpi-value" id="kpi-companies">0</div><div class="kpi-label">Empresas</div></div>',
                '  <div style="float:right;"><div id="kpi-actions" style="display:flex;gap:8px"></div></div>',
                '</div>'
            ].join('')
        });

        // Quick actions (buttons) - rendered into kpi-actions after render
        this.recentStore = new App.store.ProductsStore({ tenantId: App.auth && App.auth.getTenantId ? App.auth.getTenantId() : '' });
        this.recentGrid = new Ext.grid.GridPanel({
            region: 'center',
            title: 'Produtos recentes',
            store: this.recentStore,
            columns: [
                {header: 'SKU', dataIndex: 'SKU'},
                {header: 'Nome', dataIndex: 'Name', width: 260},
                {header: 'Preço', dataIndex: 'Price', renderer: Ext.util.Format.usMoney}
            ],
            viewConfig: { forceFit: true, deferEmptyText:false, emptyText: 'Nenhum produto recente' }
        });

        Ext.apply(this, {
            items: [
                this.kpis,
                this.recentGrid
            ]
        });

        App.view.DashboardPanel.superclass.initComponent.apply(this, arguments);

        this.on('afterrender', function(){
            console.log('[Dashboard] rendered, loading recent products');
            // render quick action buttons into kpi-actions container
            try {
                var actionsEl = Ext.get('kpi-actions');
                if (actionsEl && actionsEl.dom){
                    actionsEl.dom.innerHTML = '';
                    var btnHtml = '<button id="qa-new-product" class="qa-btn">Novo Produto</button>' +
                                  '<button id="qa-new-company" class="qa-btn">Nova Empresa</button>';
                    actionsEl.dom.innerHTML = btnHtml;
                    // attach handlers
                    Ext.get('qa-new-product').on('click', function(){ new App.view.products.ProductForm().show(); });
                    Ext.get('qa-new-company').on('click', function(){ new App.view.companies.CompanyForm().show(); });
                }
            } catch(e){ console.error(e); }

            try {
                var that = this;
                this.recentStore.load({
                    params:{ start:0, limit:10 },
                    callback: function(records, options, success){
                        console.log('[Dashboard] recentStore load callback, success=', success, 'records=', records && records.length);
                        try { if (that.recentGrid && that.recentGrid.getView) that.recentGrid.getView().refresh(); } catch(e){}
                    }
                });
            } catch(e){ console.error(e); }
            // update KPIs
            try {
                Ext.Ajax.request({
                    url: App.api.baseUrl + '/Products/tenant/' + (App.auth.getTenantId ? App.auth.getTenantId() : ''),
                    method: 'GET',
                    success: function(resp){
                        try{
                            var json = Ext.decode(resp.responseText || '{}');
                            var total = json.total || (json.data ? json.data.length : 0);
                            var el = Ext.get('kpi-products');
                            if (el) el.dom.innerText = total;
                        }catch(e){ console.error(e); }
                    },
                    failure: function(r){ console.warn('KPIs load failed', r.status); }
                });
            } catch(e){ console.error(e); }
        }, this);
    }
});

