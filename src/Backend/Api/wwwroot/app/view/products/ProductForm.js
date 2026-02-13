Ext.namespace('App.view.products');

App.view.products.ProductForm = Ext.extend(Ext.Window, {
    title: 'Produto',
    width: 600,
    modal: true,
    initComponent: function(){
        var me = this;
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            labelWidth: 120,
            items: [{
                xtype: 'textfield', fieldLabel: 'SKU', name: 'SKU', allowBlank:false
            },{
                xtype: 'textfield', fieldLabel: 'Código de Barras', name: 'Barcode'
            },{
                xtype: 'textfield', fieldLabel: 'Nome', name: 'Name', allowBlank:false
            },{
                xtype: 'textarea', fieldLabel: 'Descrição', name: 'Description'
            },{
                xtype: 'textfield', fieldLabel: 'Unidade', name: 'UnitOfMeasure', value: 'UN', allowBlank:false
            },{
                xtype: 'numberfield', fieldLabel: 'Custo', name: 'Cost', allowBlank:false, decimalPrecision:2
            },{
                xtype: 'numberfield', fieldLabel: 'Preço', name: 'Price', allowBlank:false, decimalPrecision:2
            },{
                xtype: 'numberfield', fieldLabel: 'Margem %', name: 'MarginPercent', decimalPrecision:2
            },{
                xtype: 'numberfield', fieldLabel: 'Estoque Mínimo', name: 'MinStock', decimalPrecision:2
            },{
                xtype: 'checkbox', fieldLabel: 'Controla Estoque', name: 'ControlsStock', checked: true
            },{
                xtype: 'textfield', fieldLabel: 'Imagem do Produto', name: 'file', inputType: 'file', id: 'productImage'
            },{
                xtype: 'box',
                autoEl: {
                    tag: 'img',
                    id: 'productImagePreview',
                    src: '',
                    style: 'width:128px;height:80px;object-fit:cover;border:1px solid #ccc;display:none;margin-top:8px'
                }
            }],
            buttons: [{
                text: 'Salvar',
                handler: function(){
                    if (!me.form.getForm().isValid()) return;
                    var vals = me.form.getForm().getValues();
                    // richer validations
                    var cost = parseFloat(vals.Cost || 0);
                    var price = parseFloat(vals.Price || 0);
                    if (isNaN(cost) || cost <= 0){ App.toast.error('Custo deve ser maior que zero.'); return; }
                    if (isNaN(price) || price <= 0){ App.toast.error('Preço deve ser maior que zero.'); return; }
                    if (!vals.UnitOfMeasure || vals.UnitOfMeasure.trim() === ''){ App.toast.error('Unidade é obrigatória.'); return; }
                    // calculate margin if not provided
                    if (!vals.MarginPercent || parseFloat(vals.MarginPercent) === 0){
                        vals.MarginPercent = ((price - cost) / price) * 100;
                    }
                    var isEdit = !!me.record;
                    var url = isEdit ? '/Products/' + me.record.get('Id') : '/Products';
                    var method = isEdit ? 'PUT' : 'POST';
                    App.api.request({
                        url: url,
                        method: method,
                        jsonData: vals,
                        success: function(resp){
                            App.toast.success('Produto salvo.');
                            // parse returned id (server should return created/updated object)
                            var data = Ext.decode(resp.responseText || '{}');
                            var productId = data.id || data.Id || (me.record ? me.record.get('Id') : null);
                            // if file selected, upload image
                            var fileEl = Ext.get('productImage');
                            if (fileEl && fileEl.dom && fileEl.dom.files && fileEl.dom.files.length > 0 && productId){
                                var fd = new FormData();
                                var f = fileEl.dom.files[0];
                                var allowedTypes = ['image/png','image/jpeg'];
                                var maxSize = 2 * 1024 * 1024;
                                if (allowedTypes.indexOf(f.type) === -1){
                                    App.toast.error('Tipo de arquivo inválido. Apenas PNG/JPG permitidos.');
                                    me.fireEvent('saved');
                                    me.close();
                                    return;
                                }
                                if (f.size > maxSize){
                                    App.toast.error('Arquivo muito grande. Máx 2MB.');
                                    me.fireEvent('saved');
                                    me.close();
                                    return;
                                }
                                fd.append('file', f);
                                var xhr = new XMLHttpRequest();
                                xhr.open('POST', App.api.baseUrl + '/Products/' + productId + '/upload-logo', true);
                                // attach Authorization header
                                var token = App.auth.getAccessToken();
                                if (token) xhr.setRequestHeader('Authorization', 'Bearer ' + token);
                                xhr.onload = function(){
                                    if (xhr.status >= 200 && xhr.status < 300){
                                        me.fireEvent('saved');
                                        me.close();
                                    } else {
                                        App.toast.error('Produto salvo, mas falha ao enviar imagem.');
                                        me.fireEvent('saved');
                                        me.close();
                                    }
                                };
                                xhr.send(fd);
                            } else {
                                me.fireEvent('saved');
                                me.close();
                            }
                        },
                        failure: function(){
                            App.toast.error('Erro ao salvar produto.');
                        }
                    });
                }
            },{
                text: 'Cancelar',
                handler: function(){ me.close(); }
            }]
        });
        Ext.apply(this, { items: [this.form] });
        App.view.products.ProductForm.superclass.initComponent.apply(this, arguments);
        if (this.record){
            this.form.getForm().loadRecord(this.record);
        }
        // setup image preview and file change handler (deferred to ensure DOM)
        Ext.defer(function(){
            try {
                var fileEl = Ext.get('productImage');
                var previewEl = Ext.get('productImagePreview');
                if (previewEl && this.record && this.record.get('LogoUrl')) {
                    previewEl.dom.src = this.record.get('LogoUrl');
                    previewEl.dom.style.display = 'block';
                }
                if (fileEl && fileEl.dom){
                    fileEl.on('change', function(){
                        var f = fileEl.dom.files && fileEl.dom.files[0];
                        if (f){
                            // validate type and size on client
                            var allowedTypes = ['image/png','image/jpeg'];
                            var maxSize = 2 * 1024 * 1024; // 2MB
                            if (allowedTypes.indexOf(f.type) === -1){
                                App.toast.error('Tipo de arquivo inválido. Apenas PNG/JPG permitidos.');
                                fileEl.dom.value = '';
                                var p = Ext.get('productImagePreview');
                                if (p && p.dom) p.dom.style.display = 'none';
                                return;
                            }
                            if (f.size > maxSize){
                                App.toast.error('Arquivo muito grande. Máx 2MB.');
                                fileEl.dom.value = '';
                                var p = Ext.get('productImagePreview');
                                if (p && p.dom) p.dom.style.display = 'none';
                                return;
                            }
                            var reader = new FileReader();
                            reader.onload = function(e){
                                var p = Ext.get('productImagePreview');
                                if (p && p.dom){
                                    p.dom.src = e.target.result;
                                    p.dom.style.display = 'block';
                                }
                            };
                            reader.readAsDataURL(f);
                        }
                    });
                }
            } catch(e) { /* ignore */ }
        }, 200, this);
    }
});

