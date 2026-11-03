<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewBooks.aspx.cs" Inherits="Midterm_03241_WebForms.ViewBooks" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h1><i class="fa-solid fa-list me-2"></i>Books</h1><a href="AddBook.aspx" class="btn btn-theme">Add Book</a>
    </div>
    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" />
    <div class="table-responsive">
        <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="False" CssClass="table table-striped table-hover table-theme" GridLines="None" DataKeyNames="Id" EmptyDataText="No records found." >
            <Columns>
               <asp:BoundField DataField="Id" HeaderText="ID" />
                <asp:BoundField DataField="Title" HeaderText="Title" />
                <asp:BoundField DataField="Author" HeaderText="Author" />
                <asp:BoundField DataField="Category" HeaderText="Category" />
                <asp:BoundField DataField="Price" HeaderText="Price" />
                <asp:HyperLinkField HeaderText="Edit" Text="Edit" DataNavigateUrlFields="Id" DataNavigateUrlFormatString="EditBook.aspx?id={0}" />
                <asp:HyperLinkField HeaderText="Delete" Text="Delete" DataNavigateUrlFields="Id" DataNavigateUrlFormatString="DeleteBook.aspx?id={0}" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
