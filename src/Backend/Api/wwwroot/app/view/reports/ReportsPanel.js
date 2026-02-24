Ext.namespace('App.view');

App.view.ReportsPanel = Ext.extend(Ext.Panel, {
    title: 'Relatórios',
    layout: 'border',
    initComponent: function(){
        var me = this;

        // filters (north)
        this.filters = new Ext.FormPanel({
            region: 'north',
            height: 60,
            bodyStyle: 'padding:8px',
            layout: 'hbox',
            defaults: { xtype: 'datefield', margin: '0 8 0 0' },
            items: [
                { xtype: 'datefield', fieldLabel: 'De', name: 'from', labelWidth: 30 },
                { xtype: 'datefield', fieldLabel: 'Até', name: 'to', labelWidth: 30 },
                { xtype: 'combo', fieldLabel: 'Empresa', name: 'companyId', hiddenName: 'companyId', store: new App.store.CompaniesStore({ tenantId: App.auth.getTenantId ? App.auth.getTenantId() : '' }), displayField: 'Name', valueField: 'Id', mode: 'remote', triggerAction: 'all', labelWidth: 60, width: 300 },
                { xtype: 'button', text: 'Atualizar KPIs', handler: function(){ me.loadAll(); } }
            ]
        });

        // center: chart + tables
        this.centerPanel = new Ext.Panel({
            region: 'center',
            layout: 'border',
            items: [
                { region: 'north', height: 260, xtype: 'panel', title: 'Vendas por Período', layout: 'fit', id: 'reports-sales-chart', html: '<canvas id="reports-sales-canvas" style="width:100%;height:240px"></canvas>' },
                { region: 'center', xtype: 'panel', layout: 'column', items: [
                    { columnWidth: 0.5, xtype: 'panel', title: 'Top Produtos', layout: 'fit', id: 'reports-top-products' },
                    { columnWidth: 0.5, xtype: 'panel', title: 'Contas a Receber (Resumo)', layout: 'fit', id: 'reports-accounts-summary' }
                ] }
            ]
        });

        Ext.apply(this, { items: [ this.filters, this.centerPanel ] });
        App.view.ReportsPanel.superclass.initComponent.apply(this, arguments);

        // helpers
        this.loadAll = function(){
            var vals = me.filters.getForm().getValues();
            var from = vals.from ? Ext.util.Format.date(vals.from, 'Y-m-d') : null;
            var to = vals.to ? Ext.util.Format.date(vals.to, 'Y-m-d') : null;
            var companyId = vals.companyId || '';
            if (!companyId){ App.toast.error('Selecione uma empresa'); return; }
            // sales
            App.api.request({ url: '/reports/sales?from=' + (from || '') + '&to=' + (to || '') + '&companyId=' + companyId, method: 'GET',
                success: function(resp){
                    try {
                        var obj = Ext.decode(resp.responseText || '{}');
                        var data = obj.data || [];
                        var labels = [], series = [];
                        Ext.each(data, function(d){ labels.push(d.date); series.push(d.total); });
                        // render chart with Chart.js
                        try {
                            var ctx = document.getElementById('reports-sales-canvas').getContext('2d');
                            if (me._salesChart) me._salesChart.destroy();
                            me._salesChart = new Chart(ctx, { type: 'line', data: { labels: labels, datasets: [{ label: 'Vendas', data: series, borderColor: '#2c7be5', backgroundColor: 'rgba(44,123,229,0.08)' }] }, options: { responsive: true, maintainAspectRatio: false } });
                        } catch(e){ console.error(e); }
                    } catch(e){ App.toast.error('Falha ao carregar vendas'); }
                }
            });
            // top-products
            App.api.request({ url: '/reports/top-products?top=10&companyId=' + companyId, method: 'GET',
                success: function(resp){
                    try {
                        var obj = Ext.decode(resp.responseText || '{}');
                        var data = obj.data || [];
                        var html = '<table style="width:100%"><tr><th>Produto</th><th>Qtd</th><th>Receita</th></tr>';
                        Ext.each(data, function(r){ html += '<tr><td>' + (r.name || r.productId) + '</td><td style="text-align:right">' + (r.quantity||0) + '</td><td style="text-align:right">' + (Ext.util.Format ? Ext.util.Format.usMoney(r.revenue || 0) : r.revenue) + '</td></tr>'; });
                        html += '</table>';
                        Ext.getCmp('reports-top-products').body.update(html);
                    } catch(e){ App.toast.error('Falha ao carregar top produtos'); }
                }
            });
            // accounts summary
            App.api.request({ url: '/reports/accounts-summary?companyId=' + companyId, method: 'GET',
                success: function(resp){
                    try {
                        var obj = Ext.decode(resp.responseText || '{}');
                        var totals = (obj.totals) ? obj.totals : {};
                        var html = '<div style="padding:10px"><b>Total original:</b> ' + (Ext.util.Format ? Ext.util.Format.usMoney(totals.totalOriginal||0) : totals.totalOriginal) + '<br/><b>Total pendente:</b> ' + (Ext.util.Format ? Ext.util.Format.usMoney(totals.totalRemaining||0) : totals.totalRemaining) + '</div>';
                        Ext.getCmp('reports-accounts-summary').body.update(html);
                    } catch(e){ App.toast.error('Falha ao carregar contas'); }
                }
            });
        };
    }
});

