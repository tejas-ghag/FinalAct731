<%@ Page Title="My Doubts" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyDoubts.aspx.cs" Inherits="FinalAct731.MyDoubts" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>My Doubts (Posts)</h2>
        <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mb-3"></asp:Label>

        <asp:Repeater ID="rptMyPosts" runat="server" OnItemCommand="MyPosts_ItemCommand">
            <ItemTemplate>
                <div class="card mb-3">
                    <div class="card-body">
                        <h5 class="card-title"><%# Eval("Title") %></h5>
                        <p class="card-text">
                            <strong>Subject:</strong> <%# Eval("SubjectName") %>
                        </p>

                        <%# string.IsNullOrEmpty(Eval("ImagePath").ToString()) ? "" : "<img src='" + Eval("ImagePath") + "' class='img-fluid mb-3' style='max-width: 100%; max-height: 300px;' />" %>

                        <p class="card-text"><%# Eval("Description") %></p>
                        <p class="text-muted"><small>Likes: <%# Eval("Likes") %> | Dislikes: <%# Eval("Dislikes") %></small></p>

                        <asp:HyperLink ID="hlView" runat="server" 
                            NavigateUrl='<%# "~/PostDetails.aspx?PostId=" + Eval("PostId") %>' 
                            CssClass="btn btn-sm btn-info">View Details</asp:HyperLink>

                        <asp:LinkButton ID="lbtnDelete" runat="server" CssClass="btn btn-sm btn-danger"
                            CommandArgument='<%# Eval("PostId") %>' CommandName="Delete"
                            OnClientClick="return confirm('Are you sure you want to delete this post?');">Delete</asp:LinkButton>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <asp:Label ID="lblNoPost" runat="server" CssClass="alert alert-info" Visible="false">No posts created yet</asp:Label>
    </div>
</asp:Content>
