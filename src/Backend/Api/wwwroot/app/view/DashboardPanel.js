Ext.namespace('App.view');

App.view.DashboardPanel = Ext.extend(Ext.Panel, {
    title: 'Dashboard',
    layout: 'border',
    initComponent: function(){
        var me = this;

        // KPI strip (north)
        this.kpis = new Ext.Panel({
            region: 'north',
            height: 80,
            bodyStyle: 'padding:10px',
            html: '<div style="display:flex;gap:16px"><div style="padding:8px;background:#f5f5f5;border-radius:4px">Produtos: <b id="kpi-products">0</b></div><div style="padding:8px;background:#f5f5f5;border-radius:4px">Clientes: <b id="kpi-clients">0</b></div><div style="padding:8px;background:#f5f5f5;border-radius:4px">Empresas: <b id="kpi-companies">0</b></div></div>'
        });

        // Recent products grid (center)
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

