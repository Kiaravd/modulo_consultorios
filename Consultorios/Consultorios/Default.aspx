<%@ Page Language="C#" AutoEventWireup="true" Inherits="Consultorios.Default" CodeFile="Default.aspx.cs" %>

<!DOCTYPE html>
<html>

<head>
    <title>Modulos de consultorio</title>
    <link rel="stylesheet" href="styles.css" />
</head>

<body>
    <form id="consultorios" runat="server">
        <div>
            <h1>Información de consultorios</h1>
        </div>
        <asp:Label ID="estadoRegistro" runat="server" Text="" ForeColor="Green">Crea un nuevo consultorio</asp:Label>
        <div id="BOTONES">
                <asp:Button ID="btnNuevoC" runat="server" Text="Nuevo Consultorio" 
                    CssClass="btn btn-primary" OnClick="BtnNuevoRegistro" />
                <asp:Button ID="btnListarC" runat="server" Text="Listar Consultorios" 
                    CssClass="btn btn-secondary" OnClick="BtnListarC" />
                <asp:Button ID="btnActivos" runat="server" Text="Consultorios Activos" 
                    CssClass="btn btn-info" OnClick="BtnConActivos" />
        </div>
        <asp:Panel ID="formC" runat="server" CssClass="form-panel" Visible="true">
                <h3>Registrar Nuevo Consultorio</h3>
                
                <div>
                    <label for="txtNombre">Nombre del Consultorio:</label>
                    <asp:TextBox ID="nombreC" runat="server" CssClass="form-control" 
                        placeholder="Ej: Consultorio 1"></asp:TextBox>
                </div>
                
                <div>
                    <label for="dropAreas">Área Médica:</label>
                    <asp:DropDownList ID="dropAreas" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Seleccione un área" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                
                <div>
                    <asp:CheckBox ID="check" runat="server" Text="Consultorio activo" Checked="true"/>
                 </div>
                
                <div>
                    <asp:Button ID="btnGuardar" runat="server" Text="Registrar Consultorio" 
                        CssClass="btn btn-success" OnClick="BtnGuardar_C" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-danger" OnClick="BtnCancelar" />
                </div>

                
            </asp:Panel>
        <asp:Panel ID="ListaCon" runat="server" CssClass="mt-4" Visible="false">
                <h3>Lista de Consultorios</h3>
    
        <asp:GridView ID="gridConsultorios" runat="server" 
            AutoGenerateColumns="false" 
            CssClass="table table-striped table-bordered"
            OnRowCommand="GridConsultorios_RowCommand"
            DataKeyNames="ConsultorioID">
            <Columns>
                <asp:BoundField DataField="ConsultorioID" HeaderText="ID" />
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="AreaMedica" HeaderText="Área Médica" />
                <asp:BoundField DataField="Estado" HeaderText="Activo" />
                <asp:BoundField DataField="fecha_alta" HeaderText="Fecha de alta" 
                DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="false"
                ItemStyle-CssClass="date-column" />
                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:Button ID="btnEditar" runat="server" Text="Editar" 
                            CommandName="Editar" CommandArgument='<%# Eval("ConsultorioID") %>'
                            CssClass="btn btn-warning btn-sm" />
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" 
                            CommandName="Eliminar" CommandArgument='<%# Eval("ConsultorioID") %>'
                            CssClass="btn btn-danger btn-sm" 
                            OnClientClick="return confirm('¿Está seguro de eliminar este consultorio?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </asp:Panel>

    </form>
</body>

</html>

