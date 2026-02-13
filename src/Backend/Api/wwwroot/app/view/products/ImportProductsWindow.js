Ext.namespace('App.view.products');

App.view.products.ImportProductsWindow = Ext.extend(Ext.Window, {
    title: 'Importar Produtos (CSV)',
    width: 500,
    modal: true,
    initComponent: function(){
        var me = this;
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            items: [{
                xtype: 'box',
                autoEl: {
                    tag: 'input',
                    type: 'file',
                    id: 'productsCsvFile',
                    accept: '.csv'
                }
            }],
            buttons: [{
                text: 'Importar',
                handler: function(){
                    var input = document.getElementById('productsCsvFile');
                    if (!input || !input.files || input.files.length === 0){ App.toast.error('Selecione um arquivo CSV.'); return; }
                    var file = input.files[0];
                    var reader = new FileReader();
                    reader.onload = function(e){
                        var text = e.target.result;
                        // simple CSV parse: split lines, split by comma, assumes header on first line
                        var lines = text.split(/\\r?\\n/).filter(function(l){ return l.trim().length > 0; });
                        if (lines.length < 2){ App.toast.error('CSV vazio ou sem linhas.'); return; }
                        var headers = lines[0].split(',').map(function(h){ return h.replace(/\"/g,'').trim(); });
                        var rows = lines.slice(1);
                        var total = rows.length, success = 0, failed = 0;
                        var idx = 0;
                        var next = function(){
                            if (idx >= rows.length){
                                App.toast.success('Importação finalizada. Sucesso: ' + success + ', Falhas: ' + failed);
                                me.fireEvent('imported');
                                me.close();
                                return;
                            }
                            var cols = rows[idx].split(',');
                            var obj = {};
                            for (var i=0;i<headers.length;i++){
                                var key = headers[i];
                                var val = (cols[i] || '').replace(/^\"|\"$/g,'').trim();
                                obj[key] = val;
                            }
                            // map common headers to API DTO
                            var dto = {
                                TenantId: App.auth.getTenantId(),
                                SKU: obj.SKU || obj.sku,
                                Barcode: obj.Barcode || obj.barcode || '',
                                Name: obj.Name || obj.name || '',
                                Description: obj.Description || obj.description || '',
                                UnitOfMeasure: obj.UnitOfMeasure || obj.unit || 'UN',
                                Cost: parseFloat(obj.Cost || obj.cost || 0),
                                Price: parseFloat(obj.Price || obj.price || 0),
                                MarginPercent: parseFloat(obj.MarginPercent || obj.marginPercent || 0),
                                MinStock: parseFloat(obj.MinStock || obj.minStock || 0),
                                ControlsStock: (obj.ControlsStock || obj.controlsStock || 'true').toLowerCase()==='true'
                            };
                            App.api.request({
                                url: '/Products',
                                method: 'POST',
                                jsonData: dto,
                                success: function(){
                                    success++;
                                    idx++;
                                    next();
                                },
                                failure: function(){
                                    failed++;
                                    idx++;
                                    next();
                                }
                            });
                        };
                        next();
                    };
                    reader.readAsText(file);
                }
            },{
                text: 'Cancelar',
                handler: function(){ me.close(); }
            }]
        });
        Ext.apply(this, { items: [ this.form ] });
        App.view.products.ImportProductsWindow.superclass.initComponent.apply(this, arguments);
    }
});

