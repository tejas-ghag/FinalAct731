<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="FinalAct731.Register" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-6">
                <h2>Register</h2>
                <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mb-3"></asp:Label>
                
                <div class="mb-3">
                    <label for="txtUsername" class="form-label">Username:</label>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername" 
                        ErrorMessage="Username is required" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>

                <div class="mb-3">
                    <label for="txtEmail" class="form-label">Email:</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" 
                        ErrorMessage="Email is required" CssClass="text-danger"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" 
                        ValidationExpression="^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$" 
                        ErrorMessage="Please enter a valid email address" CssClass="text-danger"></asp:RegularExpressionValidator>
                </div>

                <div class="mb-3">
                    <label for="txtPassword" class="form-label">Password:</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" 
                        ErrorMessage="Password is required" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>

                <div class="mb-3">
                    <label for="ddlRole" class="form-label">Role:</label>
                    <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control">
                        <asp:ListItem Value="">-- Select Year --</asp:ListItem>
                        <asp:ListItem Value="FY">First Year (FY)</asp:ListItem>
                        <asp:ListItem Value="SY">Second Year (SY)</asp:ListItem>
                        <asp:ListItem Value="TY">Third Year (TY)</asp:ListItem>
                        <asp:ListItem Value="Alumni">Alumni</asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvRole" runat="server" ControlToValidate="ddlRole" 
                        ErrorMessage="Role is required" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>

                <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-primary" OnClick="btnRegister_Click" />
                <asp:HyperLink ID="hlLogin" runat="server" NavigateUrl="~/Login.aspx" CssClass="ms-2">Already have account? Login</asp:HyperLink>
            </div>
        </div>
    </div>
</asp:Content>
