using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System.Collections.Generic;
using System.Text;

namespace ThucHanhRevit
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                Wall wall = elem as Wall;
                if (wall != null)
                    getFacesAndEdges(wall);
            }
            return Result.Succeeded;
        }
        private void getFacesAndEdges(Wall wall)
        {
            // set the related parameters for the level of information,
            //we will use default value here
            Options opt = new Options();
            //Phương thức này sẽ giúp lấy các đối tượng hình học của tường, bao gồm solid, face, Line
            GeometryElement geomElem = wall.get_Geometry(opt);
            List<XYZ> listPoint = new List<XYZ>();
            foreach (GeometryObject geomObj in geomElem)
            {
                //for each geomertry object, get solids 
                Solid geomSolid = geomObj as Solid;
                if (geomSolid != null)
                {
                    //each solid will contain faces and edges, we will count for the number and the area
                    int faces = 0;
                    int edges = 0;
                    double totalArea = 0;
                    foreach (Face geomFace in geomSolid.Faces)
                    {
                        faces++;
                        totalArea += geomFace.Area * 0.3048 * 0.3048; // use SI UNIT
                    }
                    foreach (Edge geomEdge in geomSolid.Edges)
                    {
                        edges++;
                        Curve edgeCurve = geomEdge.AsCurve();
                        XYZ startPoint = edgeCurve.GetEndPoint(0);
                        XYZ endPoint = edgeCurve.GetEndPoint(1);
                        listPoint.Add(startPoint);
                        listPoint.Add(endPoint);
                    }

                    StringBuilder sb = new StringBuilder();
                    sb.Append("Bức tường này gồm có ").Append(edges).Append(" cạnh và ").Append(faces).Append(" mặt");
                    //sb.Append(" faces, Tổng diện tích ").Append(totalArea.ToString()).AppendLine("m2");
                    // Note: ToString("f2") will erase the numbers after the third decimal place
                    TaskDialog.Show("Popup" ,sb.ToString());
                }
            }
            TaskDialog.Show("Popup" ,"Các điểm của bức tường là: " + String.Join(", ", listPoint.Select(p => p.ToString())));
        }
    }
}
