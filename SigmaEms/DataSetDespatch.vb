Partial Class DataSetDespatch
    Partial Public Class DespatchDataTable
    End Class

    Partial Public Class DespatchSerialNumbersDataTable
        Private Sub DespatchSerialNumbersDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
            If (e.Column.ColumnName = Me.CustomerSerialNumberColumn.ColumnName) Then
                'Add user code here
            End If

        End Sub

    End Class

    Partial Public Class ProductsListDataTable
        Private Sub ProductsListDataTable_ProductsListRowChanging(sender As Object, e As ProductsListRowChangeEvent) Handles Me.ProductsListRowChanging

        End Sub

    End Class
End Class
