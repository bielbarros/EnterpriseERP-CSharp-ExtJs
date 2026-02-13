Ext.namespace('App.view.companies');

App.view.companies.CompanyForm = Ext.extend(Ext.Window, {
    title: 'Empresa',
    width: 700,
    modal: true,
    initComponent: function(){
        var me = this;
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            labelWidth: 140,
            items: [{
                xtype: 'textfield', fieldLabel: 'Nome', name: 'Name', allowBlank:false
            },{
                xtype: 'textfield', fieldLabel: 'CNPJ', name: 'Cnpj', allowBlank:false
            },{
                xtype: 'textfield', fieldLabel: 'Rua', name: 'Street'
            },{
                xtype: 'textfield', fieldLabel: 'Número', name: 'Number'
            },{
                xtype: 'textfield', fieldLabel: 'Complemento', name: 'Complement'
            },{
                xtype: 'textfield', fieldLabel: 'Bairro', name: 'Neighborhood'
            },{
                xtype: 'textfield', fieldLabel: 'Cidade', name: 'City'
            },{
                xtype: 'textfield', fieldLabel: 'Estado', name: 'State'
            },{
                xtype: 'textfield', fieldLabel: 'CEP', name: 'PostalCode'
            },{
                xtype: 'textfield', fieldLabel: 'Logo', name: 'file', inputType: 'file', id: 'companyLogo'
            },{
                xtype: 'box',
                autoEl: {
                    tag: 'img',
                    id: 'companyLogoPreview',
                    src: '',
                    style: 'width:160px;height:90px;object-fit:cover;border:1px solid #ccc;display:none;margin-top:8px'
                }
            }],
            buttons: [{
                text: 'Salvar',
                handler: function(){
                    if (!me.form.getForm().isValid()) return;
                    var vals = me.form.getForm().getValues();
                    // simple CNPJ front validation (length)
                    var cnpj = (vals.Cnpj || '').replace(/\\D/g,'');
                    if (cnpj.length !== 14){ App.toast.error('CNPJ inválido.'); return; }
                    var isEdit = !!me.record;
                    var url = isEdit ? '/Companies/' + me.record.get('Id') : '/Companies';
                    var method = isEdit ? 'PUT' : 'POST';
                    App.api.request({
                        url: url,
                        method: method,
                        jsonData: vals,
                        success: function(resp){
                            App.toast.success('Empresa salva.');
                            var data = Ext.decode(resp.responseText || '{}');
                            var companyId = data.id || data.Id || (me.record ? me.record.get('Id') : null);
                            // upload logo if selected
                            var fileEl = Ext.get('companyLogo');
                            if (fileEl && fileEl.dom && fileEl.dom.files && fileEl.dom.files.length > 0 && companyId){
                                var f = fileEl.dom.files[0];
                                var allowedTypes = ['image/png','image/jpeg'];
                                var maxSize = 2 * 1024 * 1024;
                                if (allowedTypes.indexOf(f.type) === -1){ App.toast.error('Tipo inválido.'); me.fireEvent('saved'); me.close(); return; }
                                if (f.size > maxSize){ App.toast.error('Arquivo muito grande.'); me.fireEvent('saved'); me.close(); return; }
                                var fd = new FormData();
                                fd.append('file', f);
                                var xhr = new XMLHttpRequest();
                                xhr.open('POST', App.api.baseUrl + '/Companies/' + companyId + '/upload-logo', true);
                                var token = App.auth.getAccessToken();
                                if (token) xhr.setRequestHeader('Authorization', 'Bearer ' + token);
                                xhr.onload = function(){
                                    if (xhr.status >= 200 && xhr.status < 300){
                                        me.fireEvent('saved');
                                        me.close();
                                    } else {
                                        App.toast.error('Empresa salva, mas falha ao enviar logo.');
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
                        failure: function(){ App.toast.error('Erro ao salvar empresa.'); }
                    });
                }
            },{
                text: 'Cancelar', handler: function(){ me.close(); }
            }]
        });
        Ext.apply(this, { items: [this.form] });
        App.view.companies.CompanyForm.superclass.initComponent.apply(this, arguments);
        if (this.record){
            this.form.getForm().loadRecord(this.record);
        }
        Ext.defer(function(){
            try {
                var fileEl = Ext.get('companyLogo');
                var previewEl = Ext.get('companyLogoPreview');
                if (previewEl && this.record && this.record.get('LogoUrl')) {
                    previewEl.dom.src = this.record.get('LogoUrl');
                    previewEl.dom.style.display = 'block';
                }
                if (fileEl && fileEl.dom){
                    fileEl.on('change', function(){
                        var f = fileEl.dom.files && fileEl.dom.files[0];
                        if (f){
                            var allowedTypes = ['image/png','image/jpeg'];
                            var maxSize = 2 * 1024 * 1024;
                            if (allowedTypes.indexOf(f.type) === -1){
                                App.toast.error('Tipo de arquivo inválido. Apenas PNG/JPG permitidos.');
                                fileEl.dom.value = '';
                                var p = Ext.get('companyLogoPreview');
                                if (p && p.dom) p.dom.style.display = 'none';
                                return;
                            }
                            if (f.size > maxSize){
                                App.toast.error('Arquivo muito grande. Máx 2MB.');
                                fileEl.dom.value = '';
                                var p = Ext.get('companyLogoPreview');
                                if (p && p.dom) p.dom.style.display = 'none';
                                return;
                            }
                            var reader = new FileReader();
                            reader.onload = function(e){
                                var p = Ext.get('companyLogoPreview');
                                if (p && p.dom){
                                    p.dom.src = e.target.result;
                                    p.dom.style.display = 'block';
                                }
                            };
                            reader.readAsDataURL(f);
                        }
                    });
                }
            } catch(e) {}
        }, 200, this);
    }
});

