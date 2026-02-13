<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="FinalAct731.Login" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-6">
                <h2>Login</h2>
                <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mb-3"></asp:Label>

                <div class="mb-3">
                    <label for="txtUsername" class="form-label">Username or Email:</label>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername" 
                        ErrorMessage="Username or Email is required" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>

                <div class="mb-3">
                    <label for="txtPassword" class="form-label">Password:</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" 
                        ErrorMessage="Password is required" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>

                <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-primary" OnClick="btnLogin_Click" />
                <asp:HyperLink ID="hlRegister" runat="server" NavigateUrl="~/Register.aspx" CssClass="ms-2">Don't have account? Register</asp:HyperLink>
            </div>
        </div>
    </div>
</asp:Content>
