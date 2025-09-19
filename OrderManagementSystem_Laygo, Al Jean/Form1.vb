Public Class Form1
    Private Sub btnPlaceOrder_Click(sender As Object, e As EventArgs) Handles btnPlaceOrder.Click
        Dim customerName As String = txtCustomerName.Text

        If cmbBeverage.SelectedItem Is Nothing Then
            MessageBox.Show("Please Select A Beverage")
            Exit Sub
        End If

        Dim beverage As String = cmbBeverage.SelectedItem.ToString()
        Dim price As Decimal = 0

        Select Case beverage
            Case "Espresso"
                price = 120
                Exit Select
            Case "Latte"
                price = 150
                Exit Select
            Case "Cappuccino"
                price = 160
                Exit Select
            Case "Americano"
                price = 130
                Exit Select
            Case "Mocha"
                price = 170
                Exit Select
        End Select

        Dim quantity As Integer = CInt(numQuantity.Value)
        Dim subtotal As Decimal = price * quantity

        Dim discount As Decimal = 0
        If chkDiscount.Checked Then
            discount = subtotal * 0.1
        End If
        Dim total As Decimal = subtotal - discount

        lblSubtotal.Text = "$" & subtotal.ToString("0.00")
        lblDiscount.Text = "$" & discount.ToString("0.00")
        lblTotal.Text = "$" & total.ToString("0.00")

        MessageBox.Show(
            "Customer: " & customerName & vbCrLf &
            "Beverage: " & beverage & vbCrLf &
            "Quantity: " & quantity & vbCrLf &
            "Subtotal: $" & subtotal.ToString("0.00") & vbCrLf &
            "Discount: $" & discount.ToString("0.00") & vbCrLf &
            "Total: $" & total.ToString("0.00"),
            "Order Summary"
        )
    End Sub
End Class