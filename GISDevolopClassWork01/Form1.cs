using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geometry;
using ESRI.ArcGIS.DataSourcesFile;
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.Controls;
using GISDevolopClassWork01.Enums;
using GISDevolopClassWork01.GeoProcessor.GpExecuteForms;
using GISDevolopClassWork01.HelperClasses;

namespace GISDevolopClassWork01
{
    public partial class Form1 : Form
    {
        HSVLiveViewForm hsvLiveViewForm;

        private IMapDocument globalMapDocument;
        private string globalMapDocumentFullPath = "";

        bool isFileNameDialogDisplay = false;
        int vectorOpenMode = 0;
        int rasterOpenMode = 0;

        public Form1()
        {
            InitializeComponent();

            initState();

            
        }

        MapMouseActionModeEnum mapMouseActionMode;
        FrameIdentifyShapeEnum frameIdentifyShape;
        private IdentifyOperationModeEnum identifyOperationMode;

        private void initState()
        {
            mapMouseActionMode = MapMouseActionModeEnum.None;
            defaultActionToolStripMenuItem.Checked = true;

            frameIdentifyShape = FrameIdentifyShapeEnum.Rectangle;
            rectangleIdentifyShapeToolStripMenuItem.Checked = true;

            identifyOperationMode = IdentifyOperationModeEnum.SpatialQueryBased;
            spatialQueryIdentifyModeToolStripMenuItem.Checked = true;
        }

        private void initHsvLiveViewForm(int initHue, int initSaturation, int initValue)
        {
            hsvLiveViewForm = new HSVLiveViewForm(initHue, initSaturation, initValue);
            hsvLiveViewForm.HsvColorValueChanged += updateRendererHsvColor;
        }

        private void updateRendererHsvColor(IHsvColor hsvColor)
        {
            try
            {
                IFeatureLayer featureLayer = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1)[0];

                setSimpleRenderer(featureLayer, hsvColor);
            }
            catch
            {
                MessageBox.Show("颜色符号渲染失败");
            }
        }

        private void setSimpleRenderer(IFeatureLayer featureLayer, IColor newColor)
        {
            try
            {
                if (featureLayer is IGeoFeatureLayer geoFeatureLayer)
                {
                    IFeatureRenderer featureRenderer = geoFeatureLayer.Renderer;

                    if (featureRenderer is ISimpleRenderer simpleRenderer)
                    {
                        ISymbol symbol = simpleRenderer.Symbol;

                        // 根据符号的几何类型设置颜色
                        if (symbol is ISimpleMarkerSymbol markerSymbol)
                        {
                            markerSymbol.Color = newColor;
                            simpleRenderer.Symbol = (ISymbol)markerSymbol;
                        }
                        else if (symbol is ISimpleLineSymbol)
                        {
                            ISimpleLineSymbol lineSymbol = (ISimpleLineSymbol)symbol;
                            lineSymbol.Color = newColor;
                            simpleRenderer.Symbol = (ISymbol)lineSymbol;
                        }
                        else if (symbol is ISimpleFillSymbol)
                        {
                            ISimpleFillSymbol fillSymbol = (ISimpleFillSymbol)symbol;
                            fillSymbol.Color = newColor;
                            simpleRenderer.Symbol = (ISymbol)fillSymbol;
                        }

                        // 更新图层的渲染器
                        geoFeatureLayer.Renderer = featureRenderer;

                        // 刷新地图显示
                        axMapControl1.Refresh();
                        axMapControl1.Update();
                    }
                    else
                    {
                        esriGeometryType objectLayerShapeType = featureLayer.FeatureClass.ShapeType;

                        switch (objectLayerShapeType)
                        {
                            case esriGeometryType.esriGeometryPoint:
                                ISimpleMarkerSymbol simpleMarkerSymbol = new SimpleMarkerSymbolClass();
                                simpleMarkerSymbol.Color = newColor;

                                ISimpleRenderer simpleRenderer1 = new SimpleRendererClass();
                                simpleRenderer1.Symbol = (ISymbol)simpleMarkerSymbol;

                                geoFeatureLayer.Renderer = (IFeatureRenderer)simpleRenderer1;

                                axMapControl1.Refresh();
                                axMapControl1.Update();

                                break;
                            case esriGeometryType.esriGeometryPolyline:
                                ISimpleLineSymbol simpleLineSymbol = new SimpleLineSymbolClass();
                                simpleLineSymbol.Color = newColor;

                                ISimpleRenderer simpleRenderer2 = new SimpleRendererClass();
                                simpleRenderer2.Symbol = (ISymbol)simpleLineSymbol;

                                geoFeatureLayer.Renderer = (IFeatureRenderer)simpleRenderer2;

                                axMapControl1.Refresh();
                                axMapControl1.Update();

                                break;
                            case esriGeometryType.esriGeometryPolygon:
                                ISimpleFillSymbol simpleFillSymbol = new SimpleFillSymbolClass();
                                simpleFillSymbol.Color = newColor;

                                ISimpleRenderer simpleRenderer3 = new SimpleRendererClass();
                                simpleRenderer3.Symbol = (ISymbol)simpleFillSymbol;

                                geoFeatureLayer.Renderer = (IFeatureRenderer)simpleRenderer3;

                                axMapControl1.Refresh();
                                axMapControl1.Update();

                                break;
                            default:
                                MessageBox.Show("当前图层的形态类型不支持");
                                break;
                        }
                    }
                }

                
            }
            catch
            {
                MessageBox.Show("颜色符号渲染失败");
            }
        }

        private void setUniqueValueRenderer(IFeatureLayer featureLayer, string fieldName, esriSimpleFillStyle simpleFillStyle=esriSimpleFillStyle.esriSFSSolid,
            int startHue=70, int endHue=180, int minSaturation=20, int maxSaturation=40, int minValue=85, int maxValue=100)
        {
            IUniqueValueRenderer uniqueValueRenderer = new UniqueValueRenderer(); /*定义唯一值渲染器*/
            uniqueValueRenderer.FieldCount = 1;
            uniqueValueRenderer.set_Field(0, fieldName);

            //IFeatureLayer featureLayer = axMapControl1.get_Layer(0) as IGeoFeatureLayer;
            IFeatureClass featureClass = featureLayer.FeatureClass;
            IFeatureCursor featureCursor = featureClass.Search(null, false);

            IFields fields = featureCursor.Fields;
            int fieldIndex = fields.FindField(fieldName);


            IRandomColorRamp randomColorRamp = new RandomColorRamp();
            randomColorRamp.StartHue = startHue;
            randomColorRamp.EndHue = endHue;
            randomColorRamp.MinSaturation = minSaturation;
            randomColorRamp.MaxSaturation = maxSaturation;
            randomColorRamp.MinValue = minValue;
            randomColorRamp.MaxValue = maxValue;
            randomColorRamp.UseSeed = true;
            randomColorRamp.Seed = 114514;

            randomColorRamp.Size = featureClass.FeatureCount(null);
            randomColorRamp.CreateRamp(out _);

            IEnumColors colorEnum = randomColorRamp.Colors;
            colorEnum.Reset();

            IFeature feature;
            IColor newFeatureColor;
            while ((feature = featureCursor.NextFeature()) != null)
            {
                newFeatureColor = colorEnum.Next();

                ISimpleFillSymbol simpleFillSymbolforUVR = new SimpleFillSymbol(); /*UVR指uniqueValueRenderer*/
                simpleFillSymbolforUVR.Style = simpleFillStyle;
                simpleFillSymbolforUVR.Color = newFeatureColor;

                string featureName;
                featureName = feature.Value[fieldIndex] as string;
                uniqueValueRenderer.AddValue(featureName, fieldName, simpleFillSymbolforUVR as ISymbol);
                uniqueValueRenderer.Symbol[featureName] = simpleFillSymbolforUVR as ISymbol;
            }

            IGeoFeatureLayer geoFeatureLayer = (IGeoFeatureLayer)featureLayer;
            geoFeatureLayer.Renderer = uniqueValueRenderer as IFeatureRenderer;

            axMapControl1.Refresh();
        }

        private void setClassBreakRenderer(IFeatureLayer featureLayer, string fieldName, int breakCount, esriSimpleFillStyle simpleFillStyle = esriSimpleFillStyle.esriSFSSolid,
            int startHue = 70, int endHue = 180, int minSaturation = 20, int maxSaturation = 40, int minValue = 85, int maxValue = 100)
        {
            IClassBreaksRenderer classBreaksRenderer = new ClassBreaksRenderer();
            classBreaksRenderer.Field = fieldName;
            classBreaksRenderer.BreakCount = breakCount;

            bool isColorRampOk;
            IRandomColorRamp randomColorRamp = ColorHelperClass.GetRandomColorRamp(breakCount, out isColorRampOk, startHue, endHue, minSaturation, maxSaturation, minValue, maxValue);

            (bool canGetMinMax, double minFieldValue, double maxFieldValue) = QueryHelperClass.GetFieldMinMax(featureLayer, fieldName);

            if (isColorRampOk && canGetMinMax)
            {
                IEnumColors colorsEnum = randomColorRamp.Colors;
                colorsEnum.Reset();

                double gapBreakValue = (maxFieldValue - minFieldValue) / breakCount;
                double currentBreakCount = minFieldValue;

                for (int i = 0; i < classBreaksRenderer.BreakCount; ++i)
                {
                    IColor colorForFeature = colorsEnum.Next();
                    currentBreakCount += gapBreakValue;

                    ISimpleFillSymbol simpleFillSymbolForCBR = new SimpleFillSymbol();
                    simpleFillSymbolForCBR.Color = colorForFeature;

                    classBreaksRenderer.Break[i] = currentBreakCount;
                    classBreaksRenderer.Symbol[i] = simpleFillSymbolForCBR as ISymbol;
                }
            }

            IGeoFeatureLayer geoFeatureLayer = (IGeoFeatureLayer)featureLayer;
            geoFeatureLayer.Renderer = classBreaksRenderer as IFeatureRenderer;

            axMapControl1.Refresh();
        }

        private void setRasterRGBRenderer(IRasterLayer rasterLayer, int redBandIndex, int greenBandIndex, int blueBandIndex)
        {
            IRasterRGBRenderer rasterRGBRenderer = new RasterRGBRendererClass();
            rasterRGBRenderer.RedBandIndex = redBandIndex;
            rasterRGBRenderer.GreenBandIndex = greenBandIndex;
            rasterRGBRenderer.BlueBandIndex = blueBandIndex;

            rasterLayer.Renderer = rasterRGBRenderer as IRasterRenderer;

            axMapControl1.Refresh();
        }

        private List<DataTable> spatialQuery(ISpatialFilter spatialFilter, bool doSelect)
        {
            List<DataTable> resultDataTableList = new List<DataTable> { };

            if (axMapControl1.LayerCount != 0)
            {
                ILayer layer = axMapControl1.get_Layer(0);

                if (layer is IFeatureLayer featureLayer)
                {
                    IFeatureSelection featureSelection = featureLayer as IFeatureSelection;

                    if (doSelect)
                    {
                        featureSelection.SelectFeatures(spatialFilter, esriSelectionResultEnum.esriSelectionResultNew, false);
                    }

                    IFeatureClass featureClass = featureLayer.FeatureClass;
                    IFeatureCursor featureCursor = featureClass.Search(spatialFilter, false);

                    IFeature currentFeature = featureCursor.NextFeature();
                    while (currentFeature != null)
                    {
                        DataTable transpositionAttributesTable = new DataTable();
                        transpositionAttributesTable.Columns.Add("字段");
                        transpositionAttributesTable.Columns.Add("值");

                        for (int i = 0; i < currentFeature.Fields.FieldCount; ++i)
                        {
                            string fieldName = currentFeature.Fields.Field[i].Name;
                            esriFieldType attributeType = currentFeature.Fields.Field[i].Type;

                            DataRow dataRow = transpositionAttributesTable.NewRow();

                            switch (attributeType)
                            {
                                case esriFieldType.esriFieldTypeSmallInteger:
                                case esriFieldType.esriFieldTypeInteger:
                                case esriFieldType.esriFieldTypeOID:
                                    dataRow[0] = fieldName;
                                    dataRow[1] = currentFeature.Value[i];
                                    break;
                                case esriFieldType.esriFieldTypeSingle:
                                case esriFieldType.esriFieldTypeDouble:
                                    dataRow[0] = fieldName;
                                    dataRow[1] = currentFeature.Value[i];
                                    break;
                                case esriFieldType.esriFieldTypeString:
                                case esriFieldType.esriFieldTypeGlobalID:
                                case esriFieldType.esriFieldTypeXML:
                                case esriFieldType.esriFieldTypeGUID:
                                    dataRow[0] = fieldName;
                                    dataRow[1] = currentFeature.Value[i];
                                    break;
                                case esriFieldType.esriFieldTypeDate:
                                    dataRow[0] = fieldName + "(不支持)";
                                    dataRow[1] = currentFeature.Value[i];
                                    break;
                                default:
                                    dataRow[0] = fieldName;
                                    dataRow[1] = currentFeature.Value[i];
                                    break;
                            }

                            transpositionAttributesTable.Rows.Add(dataRow);
                        }

                        resultDataTableList.Add(transpositionAttributesTable);

                        currentFeature = featureCursor.NextFeature();
                    }
                }
            }
            return resultDataTableList;
        }

        public DataTable GetFeatureAttributeDataTable(IFeature feature)
        {
            DataTable resultDataTable = new DataTable();
            resultDataTable.Columns.Add("字段");
            resultDataTable.Columns.Add("值");

            for (int i = 0; i < feature.Fields.FieldCount; ++i)
            {
                string fieldName = feature.Fields.Field[i].Name;
                esriFieldType attributeType = feature.Fields.Field[i].Type;

                DataRow dataRow = resultDataTable.NewRow();

                switch (attributeType)
                {
                    case esriFieldType.esriFieldTypeSmallInteger:
                    case esriFieldType.esriFieldTypeInteger:
                    case esriFieldType.esriFieldTypeOID:
                        dataRow[0] = fieldName;
                        dataRow[1] = feature.Value[i];
                        break;
                    case esriFieldType.esriFieldTypeSingle:
                    case esriFieldType.esriFieldTypeDouble:
                        dataRow[0] = fieldName;
                        dataRow[1] = feature.Value[i];
                        break;
                    case esriFieldType.esriFieldTypeString:
                    case esriFieldType.esriFieldTypeGlobalID:
                    case esriFieldType.esriFieldTypeXML:
                    case esriFieldType.esriFieldTypeGUID:
                        dataRow[0] = fieldName;
                        dataRow[1] = feature.Value[i];
                        break;
                    case esriFieldType.esriFieldTypeDate:
                        dataRow[0] = fieldName + "(不支持)";
                        dataRow[1] = feature.Value[i];
                        break;
                    default:
                        dataRow[0] = fieldName;
                        dataRow[1] = feature.Value[i];
                        break;
                }

                resultDataTable.Rows.Add(dataRow);
            }

            return resultDataTable;
        }

/*        public static IFeatureLayer CreateFeatureLayerFromGeometry(IGeometry geometry)
        {
            IFeatureClass featureClass = new FeatureClassClass();

            if (geometry is IPolygon polygon)
            {
                
            }
        }*/

        private void changeMouseActionMode(ToolStripMenuItem selectedMenuItem)
        {
            foreach (ToolStripItem item in actionModeToolStripMenuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    if (menuItem == selectedMenuItem) menuItem.Checked = true;
                    else menuItem.Checked = false;
                }
            }

            switch (selectedMenuItem.Name)
            {
                case "defaultActionToolStripMenuItem":
                    axMapControl1.CurrentTool = null;

                    mapMouseActionMode = MapMouseActionModeEnum.None;
                    break;
                case "panToolStripMenuItem":
                    ControlsMapPanToolClass panTool = new ControlsMapPanToolClass();
                    panTool.OnCreate(axMapControl1.Object);
                    axMapControl1.CurrentTool = panTool;

                    mapMouseActionMode = MapMouseActionModeEnum.Pan;
                    break;
                case "pointIdentifyToolStripMenuItem":
                    axMapControl1.CurrentTool = null;

                    mapMouseActionMode = MapMouseActionModeEnum.PointIdentify;
                    break;
                case "lineIdentifyToolStripMenuItem":
                    axMapControl1.CurrentTool = null;

                    mapMouseActionMode = MapMouseActionModeEnum.LineIdentify;
                    break;
                case "frameIdentifyToolStripMenuItem":
                    axMapControl1.CurrentTool = null;

                    mapMouseActionMode = MapMouseActionModeEnum.FrameIdentify;
                    break;
                case "pointIdentifyNearestFeatureToolStripMenuItem":
                    axMapControl1.CurrentTool = null;

                    mapMouseActionMode = MapMouseActionModeEnum.PointIdentifyNearestFeature;
                    break;
                default:
                    axMapControl1.CurrentTool = null;

                    break;
            }
        }

        private void changeFrameIdentifyShapeMode(ToolStripMenuItem selectedMenuItem)
        {
            foreach (ToolStripItem item in frameIdentifyToolStripMenuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    if (menuItem == selectedMenuItem) menuItem.Checked = true;
                    else menuItem.Checked = false;
                }
            }

            switch (selectedMenuItem.Name)
            {
                case "roundIdentifyShapeToolStripMenuItem":
                    frameIdentifyShape = FrameIdentifyShapeEnum.Round;
                    break;
                case "rectangleIdentifyShapeToolStripMenuItem":
                    frameIdentifyShape = FrameIdentifyShapeEnum.Rectangle;
                    break;
                case "polygonIdentifyShapeToolStripMenuItem":
                    frameIdentifyShape = FrameIdentifyShapeEnum.Polygon;
                    break;
                default:
                    break;
            }
        }

        private void changeIdentifyOperationMode(ToolStripMenuItem selectedMenuItem)
        {
            foreach (ToolStripItem item in identifyOperationModeToolStripMenuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    if (menuItem == selectedMenuItem) menuItem.Checked = true;
                    else menuItem.Checked = false;
                }
            }

            switch (selectedMenuItem.Name)
            {
                case "spatialQueryIdentifyModeToolStripMenuItem":
                    identifyOperationMode = IdentifyOperationModeEnum.SpatialQueryBased;
                    break;
                case "topoRelationIdentifyModeToolStripMenuItem":
                    identifyOperationMode = IdentifyOperationModeEnum.TopologicalRelationBased;
                    break;
                default:
                    break;
            }
        }

        public static void AddShapeFileToMapControl(AxMapControl mapControl, string filePath)
        {
            var fileFolderPath = System.IO.Path.GetDirectoryName(filePath);
            var fileName = System.IO.Path.GetFileName(filePath);

            int vectorOpenMode = 1;

            try
            {
                if (vectorOpenMode == 0)
                {
                    IWorkspaceFactory workspaceFactory = new ShapefileWorkspaceFactory();
                    IFeatureWorkspace featureWorkspace = (IFeatureWorkspace)workspaceFactory.OpenFromFile(System.IO.Path.GetDirectoryName(filePath), 0);
                    IFeatureClass featureClass = featureWorkspace.OpenFeatureClass(System.IO.Path.GetFileName(filePath));
                    IFeatureLayer featureLayer = new FeatureLayer
                    {
                        FeatureClass = featureClass,
                        Name = featureClass.AliasName
                    };
                    mapControl.AddLayer(featureLayer);
                }

                if (vectorOpenMode == 1)
                {
                    mapControl.AddShapeFile(fileFolderPath, fileName);
                }

            }
            catch (COMException comEx)
            {
                MessageBox.Show("矢量文件打开失败" + " " + comEx.Message);
            }
        }

        private void AddShapeFileToCurrentMap(string filePath)
        {
            #region 通过字符串分割的方法分离文件名和所在路径（已弃用）
            /*string[] fileSpilted = filePath.Split('\\');
            var fileName = fileSpilted[fileSpilted.Length - 1];
            var fileFolderPath = filePath.Substring(0, filePath.Length - fileName.Length);*/
            #endregion

            var fileFolderPath = System.IO.Path.GetDirectoryName(filePath);
            var fileName = System.IO.Path.GetFileName(filePath);

            if (isFileNameDialogDisplay)
            {
                MessageBox.Show(filePath);
                MessageBox.Show(fileName);
                MessageBox.Show(fileFolderPath);
            }

            try
            {
                if (vectorOpenMode == 0)
                {
                    IWorkspaceFactory workspaceFactory = new ShapefileWorkspaceFactory();
                    IFeatureWorkspace featureWorkspace = (IFeatureWorkspace)workspaceFactory.OpenFromFile(System.IO.Path.GetDirectoryName(filePath), 0);
                    IFeatureClass featureClass = featureWorkspace.OpenFeatureClass(System.IO.Path.GetFileName(filePath));
                    IFeatureLayer featureLayer = new FeatureLayer
                    {
                        FeatureClass = featureClass,
                        Name = featureClass.AliasName
                    };
                    axMapControl1.AddLayer(featureLayer);
                }

                if (vectorOpenMode == 1)
                {
                    axMapControl1.AddShapeFile(fileFolderPath, fileName);
                }

            }
            catch (COMException comEx)
            {
                MessageBox.Show("矢量文件打开失败" + " " + comEx.Message);
            }
        }

        private void AddRasterFileToCurrentMap(string filePath)
        {
            if (isFileNameDialogDisplay)
            {
                MessageBox.Show(filePath);
            }

            try
            {
                if (rasterOpenMode == 0)
                {
                    // 创建栅格图层并设置数据源
                    IRasterLayer rasterLayer = new RasterLayer();
                    rasterLayer.CreateFromFilePath(filePath);

                    // 添加栅格图层到MapControl
                    axMapControl1.AddLayer(rasterLayer);

                    axMapControl1.Refresh();
                }
                else if (rasterOpenMode == 1)
                {
                    // 创建栅格工作区
                    IWorkspaceFactory workspaceFactory = new RasterWorkspaceFactory();
                    IRasterWorkspace rasterWorkspace = (IRasterWorkspace)workspaceFactory.OpenFromFile(System.IO.Path.GetDirectoryName(filePath), 0);

                    // 打开栅格数据集
                    IRasterDataset rasterDataset = rasterWorkspace.OpenRasterDataset(System.IO.Path.GetFileName(filePath));

                    // 创建栅格图层并设置数据源
                    IRasterLayer rasterLayer = new RasterLayer();
                    rasterLayer.CreateFromDataset(rasterDataset);

                    // 添加栅格图层到MapControl
                    axMapControl1.AddLayer(rasterLayer);

                    axMapControl1.Refresh();
                }
            }

            catch
            {
                MessageBox.Show("栅格文件打开失败");
            }
        }

        private void SaveAndCloseCurrentMxd()
        {

        }

        private void openGridDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "TIFF图像 (*.tif;*.tiff)|*.tif;*.tiff|图像文件 (*.tif;*.tiff;*.jpg;*.jpeg;*.png;*.bmp)|*.tif;*.tiff;*.jpg;*.jpeg;*.png;*.bmp|所有文件|(*.*)";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                var filePath = openFileDialog1.FileName;
                
                AddRasterFileToCurrentMap(filePath);
            }
        }

        private void openVectorDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "矢量图形文件 (*.shp)|*.shp|所有文件|(*.*)";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                var filePath = openFileDialog1.FileName;

                AddShapeFileToCurrentMap(filePath);
            }
        }

        private void rgbToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1);

            if (featureLayers.Count != 0)
            {
                RGBSimpleRendererConfigForm rgbSimpleRendererConfigForm = new RGBSimpleRendererConfigForm(featureLayers);
                if (rgbSimpleRendererConfigForm.ShowDialog() == DialogResult.OK)
                {
                    IFeatureLayer selectedFeatureLayer = rgbSimpleRendererConfigForm.SelectedFeatureLayer;
                    byte r = rgbSimpleRendererConfigForm.Red;
                    byte g = rgbSimpleRendererConfigForm.Green;
                    byte b = rgbSimpleRendererConfigForm.Blue;

                    setSimpleRenderer(selectedFeatureLayer, ColorHelperClass.GetRgbColor(r, g, b));
                }
            }
            else
            {
                MessageBox.Show("当前暂无符合要求的图层");
            }
        }

        private void hSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1);

            if(featureLayers.Count != 0)
            {
                HSVInputForm hsvInputForm = new HSVInputForm(featureLayers);
                if (hsvInputForm.ShowDialog() == DialogResult.OK)
                {
                    //MessageBox.Show("HSV值为：" + hsvInputForm.getHue().ToString() + " " + hsvInputForm.getSaturation().ToString() + " " + hsvInputForm.getValue().ToString());
                    var hue = hsvInputForm.getHue();
                    var saturation = hsvInputForm.getSaturation();
                    var value = hsvInputForm.getValue();
                    var objectFeatureLayer = hsvInputForm.SelectedFeatureLayer;

                    setSimpleRenderer(objectFeatureLayer, ColorHelperClass.GetHsvColor(hue, saturation, value));
                }
            }
            else
            {
                MessageBox.Show("当前暂无符合要求的图层");
            }

            #region 基于Windows自带调色板获取HSV值（量纲不一致，不准确）
            /*if(colorDialog1.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("HSV值为：" + colorDialog1.Color.GetHue().ToString() + " " + colorDialog1.Color.GetSaturation().ToString() + " " + colorDialog1.Color.GetBrightness().ToString());
                var hue = colorDialog1.Color.GetHue();
                var saturation = colorDialog1.Color.GetSaturation() * 100;
                var brightness = colorDialog1.Color.GetBrightness() * 100;
                
                try
                {
                    ILayer layer = axMapControl1.get_Layer(0);
                    IGeoFeatureLayer geoFeatureLayer1 = layer as IGeoFeatureLayer;

                    IFeatureRenderer featureRenderer = geoFeatureLayer1.Renderer;

                    if (featureRenderer is ISimpleRenderer)
                    {
                        ISimpleRenderer simpleRenderer = (ISimpleRenderer)featureRenderer;
                        ISymbol symbol = simpleRenderer.Symbol;


                        // 根据几何类型设置颜色
                        if (symbol is ISimpleMarkerSymbol)
                        {
                            ISimpleMarkerSymbol markerSymbol = (ISimpleMarkerSymbol)symbol;
                            markerSymbol.Color = GetHsvColor((int)hue, (int)saturation, (int)brightness);
                            simpleRenderer.Symbol = (ISymbol)markerSymbol;
                        }
                        else if (symbol is ISimpleLineSymbol)
                        {
                            ISimpleLineSymbol lineSymbol = (ISimpleLineSymbol)symbol;
                            lineSymbol.Color = GetHsvColor((int)hue, (int)saturation, (int)brightness);
                            simpleRenderer.Symbol = (ISymbol)lineSymbol;
                        }
                        else if (symbol is ISimpleFillSymbol)
                        {
                            ISimpleFillSymbol fillSymbol = (ISimpleFillSymbol)symbol;
                            fillSymbol.Color = GetHsvColor((int)hue, (int)saturation, (int)brightness);
                            simpleRenderer.Symbol = (ISymbol)fillSymbol;
                        }

                        // 更新图层的渲染器
                        geoFeatureLayer1.Renderer = featureRenderer;

                        // 刷新地图显示
                        axMapControl1.Refresh();
                        axMapControl1.Update();
                    }
                }
                catch
                {
                    MessageBox.Show("颜色符号渲染失败");
                }
            }*/
            #endregion
        }

        private void hSVLiveViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int[] rgb = ColorHelperClass.GetFeatureLayerRgbColor(FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1)[0]);
            int[] hsv = ColorHelperClass.RgbToHsv(rgb[0], rgb[1], rgb[2]);
            initHsvLiveViewForm(hsv[0], hsv[1], hsv[2]);
            hsvLiveViewForm.Show();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(hsvLiveViewForm != null)
            {
                hsvLiveViewForm.HsvColorValueChanged -= updateRendererHsvColor;
            }
        }

        private void uniqueValueRendererToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1);

            if (featureLayers.Count != 0)
            {
                List<string> styleNames = Enum.GetNames(typeof(esriSimpleFillStyle)).ToList();
                var uniqueValueRendererConfigForm = new UniqueValueRendererConfigForm(FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1), styleNames);
                uniqueValueRendererConfigForm.ShowDialog();

                if (uniqueValueRendererConfigForm.DialogResult == DialogResult.OK && uniqueValueRendererConfigForm.getSelectedField() != "")
                {
                    IFeatureLayer selectedFeatureLayer = uniqueValueRendererConfigForm.SelectedFeatureLayer;
                    string selectedField = uniqueValueRendererConfigForm.SelectedField;
                    int selectedStyleValue = uniqueValueRendererConfigForm.SelectedStyleValue;
                    bool isHsvRangeCustomize = uniqueValueRendererConfigForm.IsHsvRangeCustomize;
                    if (isHsvRangeCustomize)
                    {
                        int startHue = uniqueValueRendererConfigForm.StartHue;
                        int endHue = uniqueValueRendererConfigForm.EndHue;
                        int minSaturation = uniqueValueRendererConfigForm.MinSaturation;
                        int maxSaturation = uniqueValueRendererConfigForm.MaxSaturation;
                        int minValue = uniqueValueRendererConfigForm.MinValue;
                        int maxValue = uniqueValueRendererConfigForm.MaxValue;

                        setUniqueValueRenderer(selectedFeatureLayer, selectedField, (esriSimpleFillStyle)selectedStyleValue, startHue, endHue, minSaturation, maxSaturation, minValue, maxValue);
                    }
                    else
                    {
                        setUniqueValueRenderer(selectedFeatureLayer, selectedField, (esriSimpleFillStyle)selectedStyleValue);
                    }
                }
            }
            else
            {
                MessageBox.Show("当前暂无符合要求的图层");
            }

        }

        private void classBreakRendererToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //IFeatureLayer currentFeatureLayer = GetFeatureLayersInMapControl(axMapControl1)[0] as IGeoFeatureLayer;
            //setClassBreakRenderer(currentFeatureLayer, "Shape_Area", 5);

            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1);

            if (featureLayers.Count != 0)
            {
                List<string> styleNames = Enum.GetNames(typeof(esriSimpleFillStyle)).ToList();
                var classBreakRendererConfigForm = new ClassBreakRendererConfigForm(FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1), styleNames);
                classBreakRendererConfigForm.ShowDialog();

                if (classBreakRendererConfigForm.DialogResult == DialogResult.OK && classBreakRendererConfigForm.SelectedField != "")
                {
                    IFeatureLayer selectedFeatureLayer = classBreakRendererConfigForm.SelectedFeatureLayer;
                    string selectedField = classBreakRendererConfigForm.SelectedField;
                    int breakCount = classBreakRendererConfigForm.BreakCount;
                    int selectedStyleValue = classBreakRendererConfigForm.SelectedStyleValue;

                    bool isHsvRangeCustomize = classBreakRendererConfigForm.IsHsvRangeCustomize;
                    if (isHsvRangeCustomize)
                    {
                        int startHue = classBreakRendererConfigForm.StartHue;
                        int endHue = classBreakRendererConfigForm.EndHue;
                        int minSaturation = classBreakRendererConfigForm.MinSaturation;
                        int maxSaturation = classBreakRendererConfigForm.MaxSaturation;
                        int minValue = classBreakRendererConfigForm.MinValue;
                        int maxValue = classBreakRendererConfigForm.MaxValue;

                        setClassBreakRenderer(selectedFeatureLayer, selectedField, breakCount, (esriSimpleFillStyle)selectedStyleValue, startHue, endHue, minSaturation, maxSaturation, minValue, maxValue);
                    }
                    else
                    {
                        setClassBreakRenderer(selectedFeatureLayer, selectedField, breakCount, (esriSimpleFillStyle)selectedStyleValue);
                    }
                }
            }
            else
            {
                MessageBox.Show("当前暂无符合要求的图层");
            }

        }

        private void rasterRGBRendererToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<IRasterLayer> rasterLayers = RasterLayerHelperClass.GetRasterLayersInMapControl(axMapControl1);
            if (rasterLayers.Count != 0)
            {
                var rasterRGBRendererConfigForm = new RasterRGBRendererConfigForm(rasterLayers);
                rasterRGBRendererConfigForm.ShowDialog();

                if (rasterRGBRendererConfigForm.DialogResult == DialogResult.OK)
                {
                    IRasterLayer rasterLayer = rasterRGBRendererConfigForm.SelectedRasterLayer;
                    int redBandIndex = rasterRGBRendererConfigForm.RedMappingBand;
                    int greenBandIndex = rasterRGBRendererConfigForm.GreenMappingBand;
                    int blueBandIndex = rasterRGBRendererConfigForm.BlueMappingBand;
                    setRasterRGBRenderer(rasterLayer, redBandIndex, greenBandIndex, blueBandIndex);
                }
            }
            else
            {
                MessageBox.Show("当前暂无符合要求的图层");
            }

        }

        private void featureAttributeQueryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1);

            if (featureLayers.Count != 0)
            {
                FeatureAttributeQueryForm featureAttributeQueryForm = new FeatureAttributeQueryForm(FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1));
                featureAttributeQueryForm.Show();
            }
            else
            {
                MessageBox.Show("当前暂无符合要求的图层");
            }
        }

        private void featureAttributeQueryByOptionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1);

            if (featureLayers.Count != 0)
            {
                FeatureAttributeQueryByOptionsForm featureAttributeQueryByOptionsForm = new FeatureAttributeQueryByOptionsForm(FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1));
                featureAttributeQueryByOptionsForm.Show();
            }
            else
            {
                MessageBox.Show("当前暂无符合要求的图层");
            }
        }

        private void openAttributeTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1);

            if (featureLayers.Count != 0)
            {
                AttributeTableForm attributeTableForm = new AttributeTableForm(featureLayers, axMapControl1);
                attributeTableForm.Show();
            }
            else
            {
                MessageBox.Show("当前暂无符合要求的图层");
            }
        }

        private void showIdentifyDisplayForm(double positionX, double positionY, List<DataTable> resultDataTableList)
        {
            Form spatialIdentifyDisplayForm = Application.OpenForms["SpatialIdentifyDisplayForm"];
            if (spatialIdentifyDisplayForm == null || spatialIdentifyDisplayForm.IsDisposed)
            {
                spatialIdentifyDisplayForm = new SpatialIdentifyDisplayForm();
                spatialIdentifyDisplayForm.Show();
            }
            SpatialIdentifyDisplayForm spatialIdentifyDisplayForm1 = spatialIdentifyDisplayForm as SpatialIdentifyDisplayForm;
            spatialIdentifyDisplayForm1.Show();

            spatialIdentifyDisplayForm1.updatePositionValue(positionX, positionY);
            spatialIdentifyDisplayForm1.updateAttributeTable(resultDataTableList);
        }

        private void axMapControl1_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {
            switch (mapMouseActionMode)
            {
                case MapMouseActionModeEnum.None:
                    break;
                case MapMouseActionModeEnum.Pan:
                    if (e.button == 1)
                    {
                        
                    }
                    break;
                case MapMouseActionModeEnum.PointIdentify:
                    if (e.button == 1)
                    {
                        IPoint queryPoint = new ESRI.ArcGIS.Geometry.Point();
                        queryPoint.PutCoords(e.mapX, e.mapY);

                        ISimpleMarkerSymbol simpleMarkerSymbol = new SimpleMarkerSymbol();
                        simpleMarkerSymbol.Color = ColorHelperClass.GetRgbColor(255, 0, 0);
                        simpleMarkerSymbol.Outline = true;
                        simpleMarkerSymbol.OutlineSize = 1.5;

                        IGraphicsContainer graphicsContainer = axMapControl1.Map as IGraphicsContainer;
                        graphicsContainer.DeleteAllElements();

                        IMarkerElement markerElement = new MarkerElementClass();
                        markerElement.Symbol = simpleMarkerSymbol;
                        IElement element = (IElement)markerElement;
                        element.Geometry = queryPoint;

                        graphicsContainer.AddElement(element, 0);

                        axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);

                        #region 基于ScreenDisplay的点绘制 会有点无法刷新的问题
                        /*axMapControl1.ActiveView.Clear();
                        axMapControl1.Refresh();

                        IScreenDisplay screenDisplay = axMapControl1.ActiveView.ScreenDisplay;
                        screenDisplay.StartDrawing(screenDisplay.hDC, (short)esriScreenCache.esriNoScreenCache);
                        screenDisplay.SetSymbol(new SimpleMarkerSymbol() as ISymbol);
                        screenDisplay.DrawPoint(queryPoint);
                        screenDisplay.FinishDrawing();*/
                        #endregion

                        ISpatialFilter spatialFilter = new SpatialFilter();
                        spatialFilter.Geometry = queryPoint;
                        spatialFilter.GeometryField = "Shape";
                        spatialFilter.SpatialRel = esriSpatialRelEnum.esriSpatialRelWithin;

                        List<DataTable> resultDataTableList = spatialQuery(spatialFilter, true);
                        
                        if (axMapControl1.LayerCount != 0)
                        {
                            ILayer layer = axMapControl1.get_Layer(0);

                            if (layer is IRasterLayer rasterLayer)
                            {
                                IRaster2 raster2 = rasterLayer.Raster as IRaster2;
                                IRasterBandCollection bandCollection = raster2.RasterDataset as IRasterBandCollection;
                                IRasterRenderer rasterRenderer = rasterLayer.Renderer;

                                int col = raster2.ToPixelColumn(queryPoint.X);
                                int row = raster2.ToPixelRow(queryPoint.Y);

                                int redBandIndex = -1, greenBandIndex = -1, blueBandIndex = -1;
                                if (rasterRenderer is IRasterRGBRenderer rgbRenderer)
                                {
                                    redBandIndex = rgbRenderer.RedBandIndex;
                                    greenBandIndex = rgbRenderer.GreenBandIndex;
                                    blueBandIndex = rgbRenderer.BlueBandIndex;
                                }

                                DataTable transpositionAttributesTable = new DataTable();
                                transpositionAttributesTable.Columns.Add("字段");
                                transpositionAttributesTable.Columns.Add("值");

                                for (int i = 0; i < bandCollection.Count; ++i)
                                {
                                    IRasterBand band = bandCollection.Item(i);
                                    string bandName = band.Bandname;
                                    object value = raster2.GetPixelValue(i, col, row);


                                    DataRow dataRow = transpositionAttributesTable.NewRow();

                                    if (rasterRenderer is IRasterRGBRenderer)
                                    {
                                        if (i == redBandIndex) dataRow[0] = bandName + " - 红色";
                                        if (i == greenBandIndex) dataRow[0] = bandName + " - 绿色";
                                        if (i == blueBandIndex) dataRow[0] = bandName + " - 蓝色";
                                    }
                                    else
                                    {
                                        dataRow[0] = bandName;
                                    }
                                    dataRow[1] = value;

                                    transpositionAttributesTable.Rows.Add(dataRow);
                                }

                                resultDataTableList.Add(transpositionAttributesTable);
                            }
                        }

                        showIdentifyDisplayForm(e.mapX, e.mapY, resultDataTableList);
                    }
                    break;
                case MapMouseActionModeEnum.LineIdentify:
                    if (e.button == 1)
                    {
                        IGeometry filterGeometry = axMapControl1.TrackLine();
                        IGraphicsContainer graphicsContainer = axMapControl1.Map as IGraphicsContainer;

                        if (graphicsContainer != null && filterGeometry != null)
                        {
                            graphicsContainer.DeleteAllElements();

                            IColor color = ColorHelperClass.GetRgbColor(255, 0, 0);

                            ILineElement lineElement = new LineElementClass();
                            lineElement.Symbol = SymbolHelperClass.GetSimpleLineSymbol(2, color);
                            IElement element = (IElement)lineElement;
                            element.Geometry = filterGeometry;

                            graphicsContainer.AddElement(element, 0);
                        }

                        axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);

                        List<DataTable> resultDataTableList = new List<DataTable>();
                        if (identifyOperationMode == IdentifyOperationModeEnum.SpatialQueryBased)
                        {
                            ISpatialFilter spatialFilter = new SpatialFilter();
                            spatialFilter.Geometry = filterGeometry;
                            spatialFilter.GeometryField = "Shape";
                            spatialFilter.SpatialRel = esriSpatialRelEnum.esriSpatialRelIntersects;

                            resultDataTableList = spatialQuery(spatialFilter, true);
                        }
                        else
                        {
                            resultDataTableList = QueryHelperClass.GetAttributeTableByTopologicalRelationship(filterGeometry, FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1)[0], esriSpatialRelationEnum.esriSpatialRelationCross, true);
                        }

                        showIdentifyDisplayForm(e.mapX, e.mapY, resultDataTableList);
                    }

                    break;
                case MapMouseActionModeEnum.FrameIdentify:
                    if (e.button == 1)
                    {
                        IGeometry filterGeometry;

                        switch (frameIdentifyShape)
                        {
                            case FrameIdentifyShapeEnum.Round:
                                filterGeometry = axMapControl1.TrackCircle();
                                break;
                            case FrameIdentifyShapeEnum.Rectangle:
                                filterGeometry = axMapControl1.TrackRectangle();
                                break;
                            case FrameIdentifyShapeEnum.Polygon:
                                filterGeometry = axMapControl1.TrackPolygon();
                                break;
                            default:
                                filterGeometry = axMapControl1.TrackRectangle();
                                break;
                        }

                        IGraphicsContainer graphicsContainer = axMapControl1.Map as IGraphicsContainer;
                        graphicsContainer.DeleteAllElements();

                        if (filterGeometry != null && !filterGeometry.IsEmpty)
                        {
                            IColor color = ColorHelperClass.GetRgbColor(255, 0, 0);

                            IFillShapeElement fillShapeElement;
                            switch (frameIdentifyShape)
                            {
                                case FrameIdentifyShapeEnum.Round:
                                    fillShapeElement = new CircleElementClass();
                                    break;
                                case FrameIdentifyShapeEnum.Rectangle:
                                    fillShapeElement = new RectangleElementClass();
                                    break;
                                case FrameIdentifyShapeEnum.Polygon:
                                    fillShapeElement = new PolygonElementClass();
                                    break;
                                default:
                                    fillShapeElement = new RectangleElementClass();
                                    break;
                            }
                            
                            fillShapeElement.Symbol = SymbolHelperClass.GetSimpleFillSymbol(color, esriSimpleFillStyle.esriSFSNull, SymbolHelperClass.GetSimpleLineSymbol(2, color));
                            IElement element = (IElement)fillShapeElement;
                            element.Geometry = filterGeometry;

                            graphicsContainer.AddElement(element, 0);
                        }

                        axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);

                        List<DataTable> resultDataTableList = new List<DataTable>();
                        
                        ISpatialFilter spatialFilter = new SpatialFilter();
                        spatialFilter.Geometry = filterGeometry;
                        spatialFilter.GeometryField = "Shape";
                        spatialFilter.SpatialRel = esriSpatialRelEnum.esriSpatialRelIntersects;

                        resultDataTableList = spatialQuery(spatialFilter, true);

                        showIdentifyDisplayForm(e.mapX, e.mapY, resultDataTableList);
                    }

                    break;
                case MapMouseActionModeEnum.PointIdentifyNearestFeature:
                    if (e.button == 1)
                    {
                        IPoint queryPoint = new ESRI.ArcGIS.Geometry.Point();
                        queryPoint.PutCoords(e.mapX, e.mapY);

                        IGraphicsContainer graphicsContainer = axMapControl1.Map as IGraphicsContainer;
                        graphicsContainer.DeleteAllElements();

                        IMarkerElement markerElement = new MarkerElementClass();
                        markerElement.Symbol = SymbolHelperClass.GetSimpleMarkerSymbol(5, ColorHelperClass.GetRgbColor(255, 0, 0), hasOutline:true);
                        IElement element = (IElement)markerElement;
                        element.Geometry = queryPoint;

                        graphicsContainer.AddElement(element, 0);

                        axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);

                        List<DataTable> resultDataTableList = new List<DataTable>();

                        List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1);
                        foreach (IFeatureLayer featureLayer in featureLayers)
                        {
                            double nearestDistance = double.MaxValue;
                            IFeature nearestFeature = null;
                            int nearestFid = -1;

                            IFeatureSelection featureSelection = featureLayer as IFeatureSelection;
                            featureSelection.Clear();

                            IFeatureClass featureClass = featureLayer.FeatureClass;
                            IFeatureCursor featureCursor = featureClass.Search(null, false);
                            IFeature feature = featureCursor.NextFeature();
                            while(feature != null)
                            {
                                IProximityOperator proximityOperator = feature.Shape as IProximityOperator;

                                double distance = proximityOperator.ReturnDistance(queryPoint);
                                if (distance < nearestDistance)
                                {
                                    nearestDistance = distance;
                                    nearestFeature = feature;

                                    int fieldIndex = 0;
                                    while (feature.Fields.Field[fieldIndex].Name != "FID" && feature.Fields.Field[fieldIndex] != null)
                                    {
                                        fieldIndex++;
                                    }
                                    nearestFid = (int)feature.get_Value(fieldIndex);
                                }

                                feature = featureCursor.NextFeature();
                            }

                            if (nearestFeature != null)
                            {
                                DataTable nearestDataTable = GetFeatureAttributeDataTable(nearestFeature);

                                DataRow distanceRow = nearestDataTable.NewRow();
                                distanceRow["字段"] = "点击位置距离";
                                distanceRow["值"] = nearestDistance;
                                nearestDataTable.Rows.InsertAt(distanceRow, 0);

                                resultDataTableList.Add(nearestDataTable);
                            }

                            if (nearestFid != -1)
                            {
                                IQueryFilter queryFilter = new QueryFilterClass();
                                queryFilter.WhereClause = "FID = " + nearestFid;
                                featureSelection.SelectFeatures(queryFilter, esriSelectionResultEnum.esriSelectionResultAdd, false);
                            }
                        }

                        showIdentifyDisplayForm(e.mapX, e.mapY, resultDataTableList);
                    }

                    break;
                default:
                    break;
            }
        }

        private void axMapControl1_OnMouseUp(object sender, IMapControlEvents2_OnMouseUpEvent e)
        {
            switch (mapMouseActionMode)
            {
                case MapMouseActionModeEnum.None:
                    break;
                case MapMouseActionModeEnum.Pan:
                    break;
                default:
                    break;
            }
        }

        private void actionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menuItem = sender as ToolStripMenuItem;
            changeMouseActionMode(menuItem);
        }

        private void frameIdentifyShapeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menuItem = sender as ToolStripMenuItem;
            changeFrameIdentifyShapeMode(menuItem);
        }

        private void displayTopFeatureBoundaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1, esriGeometryType.esriGeometryPolygon);
            IActiveView activeView = axMapControl1.ActiveView;

            IColor lineColor = ColorHelperClass.GetRgbColor(255, 0, 0);
            ISymbol lineSymbol = SymbolHelperClass.GetSimpleLineSymbol(2, lineColor) as ISymbol;

            if (featureLayers.Count != 0)
            {
                List<IGeometry> boundaryGeoList = FeatureLayerHelperClass.GetFeatureBoundaryGeometryList(featureLayers[0], null);

                foreach (IGeometry boundaryGeo in boundaryGeoList)
                {
                    if (boundaryGeo is IPolyline)
                    {
                        activeView.ScreenDisplay.StartDrawing(activeView.ScreenDisplay.hDC, (int)esriScreenCache.esriNoScreenCache);
                        activeView.ScreenDisplay.SetSymbol(lineSymbol);
                        activeView.ScreenDisplay.DrawPolyline(boundaryGeo);
                        activeView.ScreenDisplay.FinishDrawing();
                    }
                }
            }
            else
            {
                MessageBox.Show("没有符合要求的面要素图层");
            }
        }

        private void displayTopFeatureConvexHullToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1, esriGeometryType.esriGeometryPolygon);
            IActiveView activeView = axMapControl1.ActiveView;

            IColor polygonColor = ColorHelperClass.GetRgbColor(255, 0, 0);
            ISymbol polygonSymbol = SymbolHelperClass.GetSimpleFillSymbol(polygonColor, esriSimpleFillStyle.esriSFSCross) as ISymbol;

            if (featureLayers.Count != 0)
            {
                List<IGeometry> hullGeoList = FeatureLayerHelperClass.GetConvexHullGeometryList(featureLayers[0], null);

                foreach (IGeometry hullGeo in hullGeoList)
                {
                    if (hullGeo is IPolygon)
                    {
                        activeView.ScreenDisplay.StartDrawing(activeView.ScreenDisplay.hDC, (int)esriScreenCache.esriNoScreenCache);
                        activeView.ScreenDisplay.SetSymbol(polygonSymbol);
                        activeView.ScreenDisplay.DrawPolygon(hullGeo);
                        activeView.ScreenDisplay.FinishDrawing();
                    }
                }
            }
            else
            {
                MessageBox.Show("没有符合要求的面要素图层");
            }
        }

        private void displayTopFeatureRecFrameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IColor polygonColor = ColorHelperClass.GetRgbColor(255, 0, 0);
            ISymbol polygonSymbol = SymbolHelperClass.GetSimpleFillSymbol(polygonColor, esriSimpleFillStyle.esriSFSCross) as ISymbol;
            IActiveView activeView = axMapControl1.ActiveView;

            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1, esriGeometryType.esriGeometryPolygon);

            IQueryFilter queryFilter = new QueryFilterClass();

            if (featureLayers.Count != 0)
            {
                List<IGeometry> frameGeometries = FeatureLayerHelperClass.GetPolygonRangeFrameGeometryList(featureLayers[0], queryFilter);

                foreach (IGeometry frameGeometry in frameGeometries)
                {
                    if (frameGeometry is IPolygon)
                    {
                        activeView.ScreenDisplay.StartDrawing(activeView.ScreenDisplay.hDC, (int)esriScreenCache.esriNoScreenCache);
                        activeView.ScreenDisplay.SetSymbol(polygonSymbol);
                        activeView.ScreenDisplay.DrawPolygon(frameGeometry);
                        activeView.ScreenDisplay.FinishDrawing();
                    }
                }
            }
            else
            {
                MessageBox.Show("没有符合要求的面要素图层");
            }
        }

        private void clearSelectedDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (axMapControl1.Map is IGraphicsContainer graphicsContainer)
            {
                graphicsContainer.DeleteAllElements();
            }

            //axMapControl1.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);

            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1);
            foreach (IFeatureLayer featureLayer in featureLayers)
            {
                if (featureLayer is IFeatureSelection featureSelection)
                {
                    featureSelection.Clear();
                }
            }

            axMapControl1.Refresh();
        }

        private void clearDrawMarkerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (axMapControl1.Map is IGraphicsContainer graphicsContainer)
            {
                graphicsContainer.DeleteAllElements();
            }

            axMapControl1.Refresh();
        }

        private void unionTopFeatureLayerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IColor polygonColor = ColorHelperClass.GetRgbColor(255, 0, 0);
            ISymbol polygonSymbol = SymbolHelperClass.GetSimpleFillSymbol(polygonColor, esriSimpleFillStyle.esriSFSCross) as ISymbol;
            IActiveView activeView = axMapControl1.ActiveView;

            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1, esriGeometryType.esriGeometryPolygon);
            if (featureLayers.Count != 0)
            {
                if (!(featureLayers[0].FeatureClass is IGeoDataset geoDataset0)) return;
                ISpatialReference spatialReference = geoDataset0.SpatialReference;

                IPolygon unionedPolygon = FeatureLayerHelperClass.UnionFeatureLayers(featureLayers, spatialReference);

                if (unionedPolygon == null) return;
                activeView.ScreenDisplay.StartDrawing(activeView.ScreenDisplay.hDC, (int)esriScreenCache.esriNoScreenCache);
                activeView.ScreenDisplay.SetSymbol(polygonSymbol);
                activeView.ScreenDisplay.DrawPolygon(unionedPolygon);
                activeView.ScreenDisplay.FinishDrawing();

            }
            else
            {
                MessageBox.Show("没有符合要求的面要素图层");
            }
        }

        private void getSpatialRelBetweenFeaturesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<IFeatureLayer> featureLayers = FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1);
            if (featureLayers.Count != 0)
            {
                GetSpatialRelBetweenFeaturesConfigForm getSpatialRelBetweenFeaturesConfigForm =
                    new GetSpatialRelBetweenFeaturesConfigForm(featureLayers);
                getSpatialRelBetweenFeaturesConfigForm.Show();
            }
            else
            {
                MessageBox.Show("没有符合要求的要素图层");
            }
        }
        
        private void identifyModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menuItem = sender as ToolStripMenuItem;
            changeIdentifyOperationMode(menuItem);
        }

        private void bufferAnalysisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BufferAnalysisForm bufferAnalysisForm = new BufferAnalysisForm(axMapControl1);

            bufferAnalysisForm.Show();
        }

        private void openMxDocumentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool continueResult = showSaveInquiryMessageBox();

            if (!continueResult) return;
            
            if (openMxdFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string mxdPath = openMxdFileDialog.FileName;

                    if (axMapControl1.CheckMxFile(mxdPath))
                    {
                        axMapControl1.ClearLayers();
                        switchMapOptionsToolStripMenuItem.DropDownItems.Clear();

                        IMapDocument mapDocument = new MapDocumentClass();
                        mapDocument.Open(mxdPath);
                        IActiveView activeView = mapDocument.ActiveView;
                        //IMap focusMap = mapDocument.ActiveView.FocusMap;
                        globalMapDocument = mapDocument;
                        globalMapDocumentFullPath = mxdPath;

                        if (activeView is IMap activeMap)
                        {
                            axMapControl1.Map = activeMap;
                        }
                        else
                        {
                            activeMap = mapDocument.Map[0];
                        }

                        for (int i = 0; i < mapDocument.MapCount; i++)
                        {
                            if (mapDocument.Map[i] is IMap map)
                            {
                                ToolStripMenuItem mapOptionMenuItem = new ToolStripMenuItem();
                                mapOptionMenuItem.Text = map.Name;
                                mapOptionMenuItem.Tag = map;
                                mapOptionMenuItem.Click += mapOptionMenuItem_Click;

                                if (activeMap != null && map == activeMap)
                                {
                                    axMapControl1.Map = map;
                                    mapOptionMenuItem.Checked = true;
                                }

                                switchMapOptionsToolStripMenuItem.DropDownItems.Add(mapOptionMenuItem);
                            }
                        }

                        switchMapOptionsToolStripMenuItem.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("地图文档验证失败");
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show("地图文档打开失败，内部错误：" + exception);
                }
            }
        }

        private void mapOptionMenuItem_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem clickedItem)
            {
                IMap clickedMap = clickedItem.Tag as IMap;

                axMapControl1.Map = clickedMap;
                axMapControl1.Refresh();

                foreach (ToolStripItem item in switchMapOptionsToolStripMenuItem.DropDownItems)
                {
                    if (item is ToolStripMenuItem menuItem)
                    {
                        if (menuItem == clickedItem) menuItem.Checked = true;
                        else menuItem.Checked = false;
                    }
                }
            }

        }

        private void saveMapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (globalMapDocument != null)
            {
                globalMapDocument.Save();
            }
            else
            {
                saveMxdFileDialog.Title = "保存到新地图文档";
                if (saveMxdFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string newMxdPath = saveMxdFileDialog.FileName;

                    if (File.Exists(newMxdPath))
                    {
                        MessageBox.Show("文件已存在");
                        return;
                    }
                    IMapDocument mapDocument = new MapDocumentClass();
                    mapDocument.New(newMxdPath);
                    mapDocument.ReplaceContents(axMapControl1.Map as IMxdContents);
                    mapDocument.Save();

                }
            }
        }

        private void fileTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(axMapControl1.Map.Name);
            /*int[] colors = ColorHelperClass.GetFeatureLayerHsvColor(GetFeatureLayersInMapControl(axMapControl1)[0]);
            MessageBox.Show(colors[0]+" "+colors[1]+" "+colors[2]);*/
            MessageBox.Show(System.IO.Path.GetFileName(""));
        }

        private void blockStatisticsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BlockStatisticsForm blockStatisticsForm = new BlockStatisticsForm();

            blockStatisticsForm.Show();
        }

        //用于涉及到替换或关闭当前文档但不关闭窗口的操作前，返回值为用户是否按取消按钮取消操作
        private bool showSaveInquiryMessageBox()
        {
            if (globalMapDocument == null && axMapControl1.Map.LayerCount == 0)
            {
                return true;
            }

            string mxdFileName = System.IO.Path.GetFileName(globalMapDocumentFullPath);
            if (mxdFileName == "")
            {
                mxdFileName = "新地图文档";
            }
            DialogResult saveResult = MessageBox.Show("将更改保存到" + mxdFileName + "？", "轻GIS", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);

            if (saveResult == DialogResult.Yes)
            {
                if (globalMapDocument != null)
                {
                    globalMapDocument.Save();
                }
                else
                {
                    saveMxdFileDialog.Title = "保存到新地图文档";
                    if (saveMxdFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string newMxdPath = saveMxdFileDialog.FileName;

                        if (File.Exists(newMxdPath))
                        {
                            MessageBox.Show("文件已存在");
                            return false;
                        }
                        IMapDocument mapDocument = new MapDocumentClass();
                        mapDocument.New(newMxdPath);
                        mapDocument.ReplaceContents(axMapControl1.Map as IMxdContents);
                        mapDocument.Save();

                    }
                    else
                    {
                        return false;
                    }
                }

                return true;
            }

            if (saveResult == DialogResult.No)
            {
                return true;
            }

            return false;
        }

        private void clearClosedMxdRecord()
        {
            globalMapDocument = null;
            globalMapDocumentFullPath = "";
            switchMapOptionsToolStripMenuItem.DropDownItems.Clear();
            switchMapOptionsToolStripMenuItem.Enabled = false;
        }

        private void newMapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool continueResult = showSaveInquiryMessageBox();

            if (!continueResult) return;

            IMap newMap = new MapClass();
            newMap.Name = "地图";
            axMapControl1.Map = newMap;

            clearClosedMxdRecord();

            axMapControl1.Refresh();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (globalMapDocument == null && axMapControl1.Map.LayerCount == 0)
            {
                return;
            }

            string mxdFileName = System.IO.Path.GetFileName(globalMapDocumentFullPath);
            if (mxdFileName == "")
            {
                mxdFileName = "新地图文档";
            }
            DialogResult saveResult = MessageBox.Show("将更改保存到" + mxdFileName + "？", "轻GIS", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);

            if (saveResult == DialogResult.Yes)
            {
                if (globalMapDocument != null)
                {
                    globalMapDocument.Save();
                }
                else
                {
                    saveMxdFileDialog.Title = "保存到新地图文档";
                    if (saveMxdFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string newMxdPath = saveMxdFileDialog.FileName;

                        if (File.Exists(newMxdPath))
                        {
                            MessageBox.Show("文件已存在");
                            e.Cancel = true;
                            return;
                        }
                        IMapDocument mapDocument = new MapDocumentClass();
                        mapDocument.New(newMxdPath);
                        mapDocument.ReplaceContents(axMapControl1.Map as IMxdContents);
                        mapDocument.Save();

                    }
                    else
                    {
                        e.Cancel = true;
                    }
                }
            }else if (saveResult == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }

        private void intersectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IntersectAnalysisForm intersectAnalysisForm = new IntersectAnalysisForm(axMapControl1, FeatureLayerHelperClass.GetFeatureLayersInMapControl(axMapControl1, esriGeometryType.esriGeometryPolygon));
            intersectAnalysisForm.Show();
        }
    }
}
