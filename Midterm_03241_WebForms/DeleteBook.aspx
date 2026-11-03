<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DeleteBook.aspx.cs" Inherits="Midterm_03241_WebForms.DeleteBook" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card shadow-sm form-card">
        <div class="card-body p-4">
            <h1 class="h3">Delete Book</h1>
            <p class="text-danger">Are you sure you want to delete this book?</p>
            <asp:Literal ID="litDetails" runat="server" Mode="Encode" />
            <asp:Label ID="lblMessage" runat="server" CssClass="text-danger d-block mb-3" />
            <div class="mt-4">
                <asp:Button ID="btnDelete" runat="server" Text="Confirm Delete" CssClass="btn btn-danger" OnClick="btnDelete_Click" CausesValidation="false" />
                <a class="btn btn-outline-secondary ms-2" href="ViewBooks.aspx">Cancel</a>
            </div>
        </div>
    </div>
</asp:Content>
