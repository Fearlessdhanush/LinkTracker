<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="AdTracherWebForm.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Data Page</title>
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" />
</head>
<body>

    <nav class="navbar navbar-expand-lg navbar-dark bg-dark">
        <a class="navbar-brand" href="#">aD tracker</a>
        <button class="navbar-toggler" type="button" data-toggle="collapse" data-target="#navbarNav" aria-controls="navbarNav" aria-expanded="false" aria-label="Toggle navigation">
            <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse" id="navbarNav">
          
        </div>
    </nav>

    <div class="container mt-4">
        <div class="card">
            <div class="card-header">
                <h5 class="mb-0">Data Page</h5>
            </div>
            <div class="card-body">
                <form id="dataForm" runat="server">
                    <div class="form-group">
                        <label for="txtID">ID:</label>
                        <asp:TextBox ID="txtID" runat="server" CssClass="form-control" />
                    </div>

                    <div class="form-group">
                        <label for="txtTitle">Title:</label>
                        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" />
                    </div>

                    <div class="form-group">
                        <label for="txtLink">Link:</label>
                        <asp:TextBox ID="txtLink" runat="server" CssClass="form-control" />
                    </div>

                    <div class="form-group">
                        <asp:Button ID="Button1" runat="server" Text="ADD" CssClass="btn btn-primary" OnClick="btnSubmit_Click1" />
                    </div>
                     <div class="form-group">
                         <asp:Button ID="Button2" runat="server" Text="CLICK" CssClass="btn btn-primary" OnClick="btnSubmit_Click2" />
                    </div>
                     <div class="form-group">
                          <asp:Button ID="Button3" runat="server" Text="TRACK" CssClass="btn btn-primary" OnClick="btnSubmit_Click3" />
                    </div>
                     <div class="form-group">
                             <asp:Button ID="Button4" runat="server" Text="ADD NEW" CssClass="btn btn-primary" OnClick="btnSubmit_Click4" />
                    </div>

                </form>
            </div>
        </div>
    </div>

    <script src="https://code.jquery.com/jquery-3.5.1.slim.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/@popperjs/core@2.0.8/dist/umd/popper.min.js"></script>
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>
</body>
</html>
