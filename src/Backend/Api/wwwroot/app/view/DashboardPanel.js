Ext.namespace('App.view');

App.view.DashboardPanel = Ext.extend(Ext.Panel, {
    title: 'Dashboard',
    layout: 'border',
    initComponent: function(){
        var me = this;

        // KPI strip (north) - legacy-style panels using tpl
        this.kpis = new Ext.Panel({
            region: 'north',
            height: 120,
            layout: 'column',
            bodyStyle: 'padding:10px',
            defaults: {
                xtype: 'panel',
                width: 150,
                height: 80,
                cls: 'kpi-legacy',
                bodyStyle: 'padding:10px',
                columnWidth: 0
            },
            items: [
                { title: 'Produtos', tpl: '<div class="kpi-value" id="kpi-products">{value}</div>', data: { value: 0 } },
                { title: 'Clientes', tpl: '<div class="kpi-value" id="kpi-clients">{value}</div>', data: { value: 0 } },
                { title: 'Empresas', tpl: '<div class="kpi-value" id="kpi-companies">{value}</div>', data: { value: 0 } },
                { title: 'Pedidos', tpl: '<div class="kpi-value" id="kpi-orders">{value}</div>', data: { value: 0 } },
                { title: 'Usuários', tpl: '<div class="kpi-value" id="kpi-users">{value}</div>', data: { value: 0 } },
                { title: 'Mov. Estoque', tpl: '<div class="kpi-value" id="kpi-stock">{value}</div>', data: { value: 0 } },
                { title: 'Contas a Receber', tpl: '<div class="kpi-value" id="kpi-ar">{value}</div>', data: { value: 0 } }
            ]
        });

        // Products recent store + grid (center)
        this.recentStore = new App.store.ProductsStore({ tenantId: App.auth && App.auth.getTenantId ? App.auth.getTenantId() : '' });
        this.recentGrid = new Ext.grid.GridPanel({
            region: 'center',
            title: 'Produtos recentes',
            store: this.recentStore,
            cls: 'legacy-grid',
            columns: [
                {header: 'SKU', dataIndex: 'SKU'},
                {header: 'Nome', dataIndex: 'Name', width: 260},
                {header: 'Preço', dataIndex: 'Price', renderer: Ext.util.Format.usMoney}
            ],
            viewConfig: { forceFit: true, stripeRows: true, deferEmptyText:false, emptyText: 'Nenhum produto recente', autoFill: true }
        });

        Ext.apply(this, {
            items: [
                this.kpis,
                {
                    region: 'east',
                    width: 300,
                    xtype: 'panel',
                    title: 'Ações Rápidas',
                    layout: 'fit',
                    tbar: [
                        { xtype: 'button', text: 'Novo Produto', iconCls: 'x-fa fa-plus', handler: function(){ new App.view.products.ProductForm().show(); } },
                        '-',
                        { xtype: 'button', text: 'Nova Empresa', handler: function(){ new App.view.companies.CompanyForm().show(); } }
                    ]
                },
                this.recentGrid
            ]
        });

        App.view.DashboardPanel.superclass.initComponent.apply(this, arguments);

        this.on('afterrender', function(){
            console.log('[Dashboard] rendered, loading recent products');
            // render quick action buttons into kpi-actions container
            try {
                // nothing to render here — toolbar in east panel handles quick actions
                // keep for backwards compatibility (no-op)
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
            // update KPIs (multiple resources)
            try {
                var tenantId = (App.auth && App.auth.getTenantId) ? App.auth.getTenantId() : '';

                var setKpi = function(id, value){
                    try {
                        var el = Ext.get(id);
                        if (el && el.dom) el.dom.innerText = value;
                    } catch(e){ console.error(e); }
                };

                // Products
                Ext.Ajax.request({
                    url: App.api.baseUrl + '/Products/tenant/' + tenantId,
                    method: 'GET',
                    success: function(resp){
                        try{
                            var json = Ext.decode(resp.responseText || '{}');
                            var total = json.total || (json.data ? json.data.length : 0);
                            setKpi('kpi-products', total);
                        }catch(e){ console.error(e); }
                    },
                    failure: function(r){ console.warn('Products KPI failed', r.status); }
                });

                // Clients
                Ext.Ajax.request({
                    url: App.api.baseUrl + '/Clients/tenant/' + tenantId,
                    method: 'GET',
                    success: function(resp){
                        try{
                            var json = Ext.decode(resp.responseText || '{}');
                            var total = json.total || (json.data ? json.data.length : 0);
                            setKpi('kpi-clients', total);
                        }catch(e){ console.error(e); }
                    },
                    failure: function(r){ console.warn('Clients KPI failed', r.status); }
                });

                // Companies
                Ext.Ajax.request({
                    url: App.api.baseUrl + '/Companies/tenant/' + tenantId,
                    method: 'GET',
                    success: function(resp){
                        try{
                            var json = Ext.decode(resp.responseText || '{}');
                            var total = json.total || (json.data ? json.data.length : 0);
                            setKpi('kpi-companies', total);
                        }catch(e){ console.error(e); }
                    },
                    failure: function(r){ console.warn('Companies KPI failed', r.status); }
                });

                // Orders
                Ext.Ajax.request({
                    url: App.api.baseUrl + '/Orders/tenant/' + tenantId,
                    method: 'GET',
                    success: function(resp){
                        try{
                            var json = Ext.decode(resp.responseText || '{}');
                            var total = json.total || (json.data ? json.data.length : 0);
                            setKpi('kpi-orders', total);
                        }catch(e){ console.error(e); }
                    },
                    failure: function(r){ console.warn('Orders KPI failed', r.status); }
                });

                // Users - only request if current user has Admin role (avoid 403)
                try {
                    var roles = (App && App.auth && App.auth.getRoles) ? App.auth.getRoles() : [];
                    if (roles && roles.indexOf && roles.indexOf('Admin') !== -1){
                        Ext.Ajax.request({
                            url: App.api.baseUrl + '/Users/tenant/' + tenantId,
                            method: 'GET',
                            success: function(resp){
                                try{
                                    var json = Ext.decode(resp.responseText || '{}');
                                    var total = json.total || (json.data ? json.data.length : 0);
                                    setKpi('kpi-users', total);
                                }catch(e){ console.error(e); }
                            },
                            failure: function(r){ console.warn('Users KPI failed', r.status); setKpi('kpi-users', '—'); }
                        });
                    } else {
                        setKpi('kpi-users', '—');
                    }
                } catch(e){ console.error(e); setKpi('kpi-users', '—'); }

                // Stock movements (total movements)
                Ext.Ajax.request({
                    url: App.api.baseUrl + '/Stock/movements',
                    method: 'GET',
                    success: function(resp){
                        try{
                            var json = Ext.decode(resp.responseText || '[]');
                            var total = 0;
                            if (Ext.isArray(json)) total = json.length;
                            else total = json.length || (json.data ? json.data.length : 0);
                            setKpi('kpi-stock', total);
                        }catch(e){ console.error(e); }
                    },
                    failure: function(r){ console.warn('Stock KPI failed', r.status); }
                });

                // Accounts receivable - try using reports/accounts-summary for first company
                Ext.Ajax.request({
                    url: App.api.baseUrl + '/Companies/tenant/' + tenantId,
                    method: 'GET',
                    success: function(resp){
                        try{
                            var json = Ext.decode(resp.responseText || '{}');
                            var companies = json.data || [];
                            if (companies.length > 0){
                                var compId = companies[0].id || companies[0].Id;
                                Ext.Ajax.request({
                                    url: App.api.baseUrl + '/reports/accounts-summary?companyId=' + compId,
                                    method: 'GET',
                                    success: function(r2){
                                        try{
                                            var j2 = Ext.decode(r2.responseText || '{}');
                                            var total = (j2.total !== undefined) ? j2.total : (j2.data ? j2.data.length : 0);
                                            setKpi('kpi-ar', total);
                                        }catch(e){ console.error(e); }
                                    },
                                    failure: function(rr){ console.warn('AR KPI failed', rr.status); }
                                });
                            } else {
                                setKpi('kpi-ar', 0);
                            }
                        }catch(e){ console.error(e); setKpi('kpi-ar', 0); }
                    },
                    failure: function(r){ console.warn('Companies fetch for AR failed', r.status); setKpi('kpi-ar', 0); }
                });

            } catch(e){ console.error(e); }
        }, this);
    }
});

