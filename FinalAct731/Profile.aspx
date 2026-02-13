<%@ Page Title="Profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="FinalAct731.Profile" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="row justify-content-center">
            <div class="col-md-8">
                <h2>My Profile</h2>
                <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mb-3"></asp:Label>
                <asp:Label ID="lblSuccess" runat="server" CssClass="text-success d-block mb-3"></asp:Label>

                <div class="card">
                    <div class="card-body">
                        <h4 class="mb-4">Profile Information</h4>

                        <div class="mb-3">
                            <label class="form-label">Username:</label>
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Year/Role:</label>
                            <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control">
                                <asp:ListItem Value="FY">First Year (FY)</asp:ListItem>
                                <asp:ListItem Value="SY">Second Year (SY)</asp:ListItem>
                                <asp:ListItem Value="TY">Third Year (TY)</asp:ListItem>
                                <asp:ListItem Value="Alumni">Alumni</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3">
                            <asp:Button ID="btnUpdateProfile" runat="server" Text="Update Profile" CssClass="btn btn-primary" OnClick="btnUpdateProfile_Click" />
                        </div>

                        <hr />

                        <h4>Security</h4>
                        <div class="mb-3">
                            <label for="txtNewPassword" class="form-label">New Password:</label>
                            <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <asp:Button ID="btnChangePassword" runat="server" Text="Update Password" CssClass="btn btn-warning" OnClick="btnChangePassword_Click" />
                        </div>

                        <hr />

                        <h4 class="text-danger">Danger Zone</h4>
                        <asp:Button ID="btnDeleteAccount" runat="server" Text="Delete Account" CssClass="btn btn-danger" 
                            OnClick="btnDeleteAccount_Click" OnClientClick="return confirm('Are you sure? This action cannot be undone.');" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
