<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EditBook.aspx.cs" Inherits="Midterm_03241_WebForms.EditBook" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card shadow-sm form-card">
        <div class="card-body p-4">
            <h1 class="h3 mb-4">Edit Book</h1>
            <asp:ValidationSummary ID="validationSummary" runat="server" CssClass="text-danger" ValidationGroup="Save" />
            <div class="mb-3">
                <label class="form-label" for="txtTitle">Title</label>
                <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" TextMode="SingleLine" />
                <asp:RequiredFieldValidator ID="valTitle" runat="server" ControlToValidate="txtTitle" ErrorMessage="Title is required." CssClass="text-danger" Display="Dynamic" ValidationGroup="Save" />

            </div>
            <div class="mb-3">
                <label class="form-label" for="txtAuthor">Author</label>
                <asp:TextBox ID="txtAuthor" runat="server" CssClass="form-control" TextMode="SingleLine" />
                <asp:RequiredFieldValidator ID="valAuthor" runat="server" ControlToValidate="txtAuthor" ErrorMessage="Author is required." CssClass="text-danger" Display="Dynamic" ValidationGroup="Save" />

            </div>
            <div class="mb-3">
                <label class="form-label" for="txtCategory">Category</label>
                <asp:TextBox ID="txtCategory" runat="server" CssClass="form-control" TextMode="SingleLine" />
                <asp:RequiredFieldValidator ID="valCategory" runat="server" ControlToValidate="txtCategory" ErrorMessage="Category is required." CssClass="text-danger" Display="Dynamic" ValidationGroup="Save" />

            </div>
            <div class="mb-3">
                <label class="form-label" for="txtPrice">Price</label>
                <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" TextMode="Number" step="0.01" />
                <asp:RequiredFieldValidator ID="valPrice" runat="server" ControlToValidate="txtPrice" ErrorMessage="Price is required." CssClass="text-danger" Display="Dynamic" ValidationGroup="Save" />

            </div>
            <asp:Label ID="lblMessage" runat="server" CssClass="text-danger d-block mb-3" />
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-theme" ValidationGroup="Save" OnClick="btnSave_Click" />
            <a class="btn btn-outline-secondary ms-2" href="ViewBooks.aspx">Cancel</a>

        </div>
    </div>
</asp:Content>
