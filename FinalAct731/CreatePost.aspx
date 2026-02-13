<%@ Page Title="Create Post" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CreatePost.aspx.cs" Inherits="FinalAct731.CreatePost" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="row justify-content-center">
            <div class="col-md-8">
                <h2>Create Post</h2>
                <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mb-3"></asp:Label>

                <div class="mb-3">
                    <label for="ddlSubject" class="form-label">Subject:</label>
                    <asp:DropDownList ID="ddlSubject" runat="server" CssClass="form-control"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvSubject" runat="server" ControlToValidate="ddlSubject" 
                        ErrorMessage="Subject is required" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>

                <div class="mb-3">
                    <label for="txtTitle" class="form-label">Title:</label>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvTitle" runat="server" ControlToValidate="txtTitle" 
                        ErrorMessage="Title is required" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>

                <div class="mb-3">
                    <label for="txtDescription" class="form-label">Description:</label>
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="6"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" 
                        ErrorMessage="Description is required" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>

                <div class="mb-3">
                    <label for="fuImage" class="form-label">Image (Optional):</label>
                    <asp:FileUpload ID="fuImage" runat="server" CssClass="form-control" />
                </div>

                <asp:Button ID="btnCreate" runat="server" Text="Create Post" CssClass="btn btn-primary" OnClick="btnCreate_Click" />
                <asp:HyperLink ID="hlCancel" runat="server" NavigateUrl="~/Home.aspx" CssClass="ms-2 btn btn-secondary">Cancel</asp:HyperLink>
            </div>
        </div>
    </div>
</asp:Content>
