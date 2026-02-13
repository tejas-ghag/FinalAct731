
<%@ Page Title="Bookmarks" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Bookmark.aspx.cs" Inherits="FinalAct731.Bookmark" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>My Bookmarks</h2>
        <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mb-3"></asp:Label>

        <asp:Repeater ID="rptBookmarks" runat="server" OnItemCommand="Bookmarks_ItemCommand">
            <ItemTemplate>
                <div class="card mb-3">
                    <div class="card-body">
                        <h5 class="card-title"><%# Eval("Title") %></h5>
                        <p class="card-text">
                            <strong>Subject:</strong> <%# Eval("SubjectName") %> | 
                            <strong>By:</strong> <%# Eval("Username") %>
                        </p>

                        <%# string.IsNullOrEmpty(Eval("ImagePath").ToString()) ? "" : "<img src='" + Eval("ImagePath") + "' class='img-fluid mb-3' style='max-width: 100%; max-height: 300px;' />" %>

                        <p class="card-text"><%# Eval("Description") %></p>
                        <p class="text-muted"><small>Likes: <%# Eval("Likes") %> | Dislikes: <%# Eval("Dislikes") %></small></p>

                        <asp:HyperLink ID="hlView" runat="server" 
                            NavigateUrl='<%# "~/PostDetails.aspx?PostId=" + Eval("PostId") %>' 
                            CssClass="btn btn-sm btn-info">View Details</asp:HyperLink>

                        <asp:LinkButton ID="lbtnRemoveBookmark" runat="server" CssClass="btn btn-sm btn-warning"
                            CommandArgument='<%# Eval("PostId") %>' CommandName="Remove">Remove Bookmark</asp:LinkButton>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <asp:Label ID="lblNoBookmarks" runat="server" CssClass="alert alert-info" Visible="false">No bookmarks yet</asp:Label>
    </div>
</asp:Content>
