<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="FinalAct731.Home" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>All Posts</h2>
        
        <div class="mb-3">
            <div class="input-group">
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by title or subject..."></asp:TextBox>
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            </div>
        </div>

        <asp:Repeater ID="rptPosts" runat="server" OnItemCommand="Repeater_ItemCommand">
            <ItemTemplate>
                <div class="card mb-3">
                    <div class="card-body">
                        <h5 class="card-title"><%# Eval("Title") %></h5>
                        <p class="card-text">
                            <strong>Subject:</strong> <%# Eval("SubjectName") %> | 
                            <strong>By:</strong> <%# Eval("Username") %>
                        </p>
                        <p class="card-text"><%# Eval("Description") %></p>
                        
                        <asp:HyperLink ID="hlViewComments" runat="server" 
                            NavigateUrl='<%# "~/PostDetails.aspx?PostId=" + Eval("PostId") %>' 
                            CssClass="btn btn-sm btn-info">Comments (<%# Eval("CommentCount", "{0:0}") %>)</asp:HyperLink>

                        <div class="btn-group" role="group">
                            <asp:LinkButton ID="lbtnLike" runat="server" CssClass="btn btn-sm btn-outline-success"
                                CommandArgument='<%# Eval("PostId") %>' CommandName="Like">
                                Like</asp:LinkButton>
                            <span class="btn btn-sm btn-outline-secondary" style="pointer-events: none;">
                                <%# (int)Eval("Likes") - (int)Eval("Dislikes") %>
                            </span>
                            <asp:LinkButton ID="lbtnDislike" runat="server" CssClass="btn btn-sm btn-outline-danger"
                                CommandArgument='<%# Eval("PostId") %>' CommandName="Dislike">
                                Dislike</asp:LinkButton>
                        </div>

                        <asp:LinkButton ID="lbtnBookmark" runat="server" CssClass="btn btn-sm btn-warning"
                            CommandArgument='<%# Eval("PostId") %>' CommandName="Bookmark">
                            Bookmark</asp:LinkButton>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <asp:Label ID="lblNoPost" runat="server" CssClass="alert alert-info" Visible="false">No posts found</asp:Label>
    </div>
</asp:Content>
