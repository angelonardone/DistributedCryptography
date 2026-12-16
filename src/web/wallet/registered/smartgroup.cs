using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using System.Data;
using GeneXus.Data;
using com.genexus;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.WebControls;
using GeneXus.Http;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
namespace GeneXus.Programs.wallet.registered {
   public class smartgroup : GXDataArea
   {
      public smartgroup( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Wallet.registered.ChatbotDesignSystem", true);
      }

      public smartgroup( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( Guid aP0_groupId )
      {
         this.AV9groupId = aP0_groupId;
         ExecuteImpl();
      }

      protected override void ExecutePrivate( )
      {
         isStatic = false;
         webExecute();
      }

      protected override void createObjects( )
      {
         cmbavCtlgrouptype = new GXCombobox();
         chkavCtlamigroupowner = new GXCheckbox();
         chkavCtlisactive = new GXCheckbox();
      }

      protected void INITWEB( )
      {
         initialize_properties( ) ;
         if ( nGotPars == 0 )
         {
            entryPointCalled = false;
            gxfirstwebparm = GetFirstPar( "groupId");
            gxfirstwebparm_bkp = gxfirstwebparm;
            gxfirstwebparm = DecryptAjaxCall( gxfirstwebparm);
            toggleJsOutput = isJsOutputEnabled( );
            if ( context.isSpaRequest( ) )
            {
               disableJsOutput();
            }
            if ( StringUtil.StrCmp(gxfirstwebparm, "dyncall") == 0 )
            {
               setAjaxCallMode();
               if ( ! IsValidAjaxCall( true) )
               {
                  GxWebError = 1;
                  return  ;
               }
               dyncall( GetNextPar( )) ;
               return  ;
            }
            else if ( StringUtil.StrCmp(gxfirstwebparm, "gxajaxEvt") == 0 )
            {
               setAjaxEventMode();
               if ( ! IsValidAjaxCall( true) )
               {
                  GxWebError = 1;
                  return  ;
               }
               gxfirstwebparm = GetFirstPar( "groupId");
            }
            else if ( StringUtil.StrCmp(gxfirstwebparm, "gxfullajaxEvt") == 0 )
            {
               if ( ! IsValidAjaxCall( true) )
               {
                  GxWebError = 1;
                  return  ;
               }
               gxfirstwebparm = GetFirstPar( "groupId");
            }
            else
            {
               if ( ! IsValidAjaxCall( false) )
               {
                  GxWebError = 1;
                  return  ;
               }
               gxfirstwebparm = gxfirstwebparm_bkp;
            }
            if ( ! entryPointCalled && ! ( isAjaxCallMode( ) || isFullAjaxMode( ) ) )
            {
               AV9groupId = StringUtil.StrToGuid( gxfirstwebparm);
               AssignAttri("", false, "AV9groupId", AV9groupId.ToString());
            }
            if ( toggleJsOutput )
            {
               if ( context.isSpaRequest( ) )
               {
                  enableJsOutput();
               }
            }
         }
         if ( ! context.IsLocalStorageSupported( ) )
         {
            context.PushCurrentUrl();
         }
      }

      public override void webExecute( )
      {
         createObjects();
         initialize();
         INITWEB( ) ;
         if ( ! isAjaxCallMode( ) )
         {
            MasterPageObj = (GXMasterPage) ClassLoader.GetInstance("general.ui.masterunanimosidebar", "GeneXus.Programs.general.ui.masterunanimosidebar", new Object[] {context});
            MasterPageObj.setDataArea(this,false);
            ValidateSpaRequest();
            MasterPageObj.webExecute();
            if ( ( GxWebError == 0 ) && context.isAjaxRequest( ) )
            {
               enableOutput();
               if ( ! context.isAjaxRequest( ) )
               {
                  context.GX_webresponse.AppendHeader("Cache-Control", "no-store");
               }
               if ( ! context.WillRedirect( ) )
               {
                  AddString( context.getJSONResponse( )) ;
               }
               else
               {
                  if ( context.isAjaxRequest( ) )
                  {
                     disableOutput();
                  }
                  RenderHtmlHeaders( ) ;
                  context.Redirect( context.wjLoc );
                  context.DispatchAjaxCommands();
               }
            }
         }
         cleanup();
      }

      public override short ExecuteStartEvent( )
      {
         PA1G2( ) ;
         gxajaxcallmode = (short)((isAjaxCallMode( ) ? 1 : 0));
         if ( ( gxajaxcallmode == 0 ) && ( GxWebError == 0 ) )
         {
            START1G2( ) ;
         }
         return gxajaxcallmode ;
      }

      public override void RenderHtmlHeaders( )
      {
         GxWebStd.gx_html_headers( context, 0, "", "", Form.Meta, Form.Metaequiv, true);
      }

      public override void RenderHtmlOpenForm( )
      {
         if ( context.isSpaRequest( ) )
         {
            enableOutput();
         }
         context.WriteHtmlText( "<title>") ;
         context.SendWebValue( Form.Caption) ;
         context.WriteHtmlTextNl( "</title>") ;
         if ( context.isSpaRequest( ) )
         {
            disableOutput();
         }
         if ( StringUtil.Len( sDynURL) > 0 )
         {
            context.WriteHtmlText( "<BASE href=\""+sDynURL+"\" />") ;
         }
         define_styles( ) ;
         if ( nGXWrapped != 1 )
         {
            MasterPageObj.master_styles();
         }
         CloseStyles();
         if ( ( ( context.GetBrowserType( ) == 1 ) || ( context.GetBrowserType( ) == 5 ) ) && ( StringUtil.StrCmp(context.GetBrowserVersion( ), "7.0") == 0 ) )
         {
            context.AddJavascriptSource("json2.js", "?"+context.GetBuildNumber( 1450520), false, true, false);
         }
         context.AddJavascriptSource("jquery.js", "?"+context.GetBuildNumber( 1450520), false, true, false);
         context.AddJavascriptSource("gxgral.js", "?"+context.GetBuildNumber( 1450520), false, true, false);
         context.AddJavascriptSource("gxcfg.js", "?"+GetCacheInvalidationToken( ), false, true, false);
         if ( context.isSpaRequest( ) )
         {
            enableOutput();
         }
         context.AddJavascriptSource("shared/HistoryManager/HistoryManager.js", "", false, true, false);
         context.AddJavascriptSource("shared/HistoryManager/rsh/json2005.js", "", false, true, false);
         context.AddJavascriptSource("shared/HistoryManager/rsh/rsh.js", "", false, true, false);
         context.AddJavascriptSource("shared/HistoryManager/HistoryManagerCreate.js", "", false, true, false);
         context.AddJavascriptSource("Tab/BasicTabRender.js", "", false, true, false);
         context.WriteHtmlText( Form.Headerrawhtml) ;
         context.CloseHtmlHeader();
         if ( context.isSpaRequest( ) )
         {
            disableOutput();
         }
         FormProcess = " data-HasEnter=\"false\" data-Skiponenter=\"false\"";
         context.WriteHtmlText( "<body ") ;
         if ( StringUtil.StrCmp(context.GetLanguageProperty( "rtl"), "true") == 0 )
         {
            context.WriteHtmlText( " dir=\"rtl\" ") ;
         }
         bodyStyle = "" + "background-color:" + context.BuildHTMLColor( Form.Backcolor) + ";color:" + context.BuildHTMLColor( Form.Textcolor) + ";";
         if ( nGXWrapped == 0 )
         {
            bodyStyle += "-moz-opacity:0;opacity:0;";
         }
         if ( ! ( String.IsNullOrEmpty(StringUtil.RTrim( Form.Background)) ) )
         {
            bodyStyle += " background-image:url(" + context.convertURL( Form.Background) + ")";
         }
         context.WriteHtmlText( " "+"class=\"form-horizontal Form\""+" "+ "style='"+bodyStyle+"'") ;
         context.WriteHtmlText( FormProcess+">") ;
         context.skipLines(1);
         context.WriteHtmlTextNl( "<form id=\"MAINFORM\" autocomplete=\"off\" name=\"MAINFORM\" method=\"post\" tabindex=-1  class=\"form-horizontal Form\" data-gx-class=\"form-horizontal Form\" novalidate action=\""+formatLink("wallet.registered.smartgroup", new object[] {UrlEncode(AV9groupId.ToString())}, new string[] {"groupId"}) +"\">") ;
         GxWebStd.gx_hidden_field( context, "_EventName", "");
         GxWebStd.gx_hidden_field( context, "_EventGridId", "");
         GxWebStd.gx_hidden_field( context, "_EventRowId", "");
         context.WriteHtmlText( "<div style=\"height:0;overflow:hidden\"><input type=\"submit\" title=\"submit\"  disabled></div>") ;
         AssignProp("", false, "FORM", "Class", "form-horizontal Form", true);
         toggleJsOutput = isJsOutputEnabled( );
         if ( context.isSpaRequest( ) )
         {
            disableJsOutput();
         }
      }

      protected void send_integrity_footer_hashes( )
      {
         GXKey = Decrypt64( context.GetCookie( "GX_SESSION_ID"), Crypto.GetServerKey( ));
         forbiddenHiddens = new GXProperties();
         forbiddenHiddens.Add("hshsalt", "hsh"+"SmartGroup");
         forbiddenHiddens.Add("GXV1", context.localUtil.Format( (decimal)(AV10groupView.gxTpr_Grouptype), "ZZZ9"));
         forbiddenHiddens.Add("GXV2", StringUtil.RTrim( context.localUtil.Format( AV10groupView.gxTpr_Groupname, "")));
         AV10groupView.gxTpr_Amigroupowner = StringUtil.StrToBool( StringUtil.BoolToStr( AV10groupView.gxTpr_Amigroupowner));
         forbiddenHiddens.Add("GXV3", StringUtil.BoolToStr( AV10groupView.gxTpr_Amigroupowner));
         AV10groupView.gxTpr_Isactive = StringUtil.StrToBool( StringUtil.BoolToStr( AV10groupView.gxTpr_Isactive));
         forbiddenHiddens.Add("GXV4", StringUtil.BoolToStr( AV10groupView.gxTpr_Isactive));
         GxWebStd.gx_hidden_field( context, "hsh", GetEncryptedHash( forbiddenHiddens.ToString(), GXKey));
         GXUtil.WriteLogInfo("wallet\\registered\\smartgroup:[ SendSecurityCheck value for]"+forbiddenHiddens.ToJSonString());
      }

      protected void SendCloseFormHiddens( )
      {
         /* Send hidden variables. */
         /* Send saved values. */
         send_integrity_footer_hashes( ) ;
         if ( context.isAjaxRequest( ) )
         {
            context.httpAjaxContext.ajax_rsp_assign_sdt_attri("", false, "Groupview", AV10groupView);
         }
         else
         {
            context.httpAjaxContext.ajax_rsp_assign_hidden_sdt("Groupview", AV10groupView);
         }
         GxWebStd.gx_hidden_field( context, "vGROUPID", AV9groupId.ToString());
         GxWebStd.gx_hidden_field( context, "vCOMPONENTNAME", StringUtil.RTrim( AV11componentName));
         if ( context.isAjaxRequest( ) )
         {
            context.httpAjaxContext.ajax_rsp_assign_sdt_attri("", false, "vGROUPVIEW", AV10groupView);
         }
         else
         {
            context.httpAjaxContext.ajax_rsp_assign_hidden_sdt("vGROUPVIEW", AV10groupView);
         }
         GxWebStd.gx_hidden_field( context, "TABS_Activepagecontrolname", StringUtil.RTrim( Tabs_Activepagecontrolname));
         GxWebStd.gx_hidden_field( context, "TABS_Pagecount", StringUtil.LTrim( StringUtil.NToC( (decimal)(Tabs_Pagecount), 9, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "TABS_Class", StringUtil.RTrim( Tabs_Class));
         GxWebStd.gx_hidden_field( context, "TABS_Historymanagement", StringUtil.BoolToStr( Tabs_Historymanagement));
         GxWebStd.gx_hidden_field( context, "TABS_Activepagecontrolname", StringUtil.RTrim( Tabs_Activepagecontrolname));
      }

      public override void RenderHtmlCloseForm( )
      {
         SendCloseFormHiddens( ) ;
         GxWebStd.gx_hidden_field( context, "GX_FocusControl", GX_FocusControl);
         SendAjaxEncryptionKey();
         SendSecurityToken((string)(sPrefix));
         SendComponentObjects();
         SendServerCommands();
         SendState();
         if ( context.isSpaRequest( ) )
         {
            disableOutput();
         }
         context.WriteHtmlTextNl( "</form>") ;
         if ( context.isSpaRequest( ) )
         {
            enableOutput();
         }
         include_jscripts( ) ;
         if ( ! ( WebComp_Comp_grouptype == null ) )
         {
            WebComp_Comp_grouptype.componentjscripts();
         }
         if ( ! ( WebComp_Comp_walletbalance == null ) )
         {
            WebComp_Comp_walletbalance.componentjscripts();
         }
         if ( ! ( WebComp_Comp_signatures == null ) )
         {
            WebComp_Comp_signatures.componentjscripts();
         }
         if ( ! ( WebComp_Comp_bountywallet == null ) )
         {
            WebComp_Comp_bountywallet.componentjscripts();
         }
         if ( ! ( WebComp_Comp_passwords == null ) )
         {
            WebComp_Comp_passwords.componentjscripts();
         }
         if ( ! ( WebComp_Comp_tags == null ) )
         {
            WebComp_Comp_tags.componentjscripts();
         }
         if ( ! ( WebComp_Comp_groupaddresses == null ) )
         {
            WebComp_Comp_groupaddresses.componentjscripts();
         }
         if ( ! ( WebComp_Comp_grouppaymentrequests == null ) )
         {
            WebComp_Comp_grouppaymentrequests.componentjscripts();
         }
         if ( ! ( WebComp_Comp_grouptransactions == null ) )
         {
            WebComp_Comp_grouptransactions.componentjscripts();
         }
         if ( ! ( WebComp_Comp_groupchat == null ) )
         {
            WebComp_Comp_groupchat.componentjscripts();
         }
      }

      public override void RenderHtmlContent( )
      {
         gxajaxcallmode = (short)((isAjaxCallMode( ) ? 1 : 0));
         if ( ( gxajaxcallmode == 0 ) && ( GxWebError == 0 ) )
         {
            context.WriteHtmlText( "<div") ;
            GxWebStd.ClassAttribute( context, "gx-ct-body"+" "+(String.IsNullOrEmpty(StringUtil.RTrim( Form.Class)) ? "form-horizontal Form" : Form.Class)+"-fx");
            context.WriteHtmlText( ">") ;
            WE1G2( ) ;
            context.WriteHtmlText( "</div>") ;
         }
      }

      public override void DispatchEvents( )
      {
         EVT1G2( ) ;
      }

      public override bool HasEnterEvent( )
      {
         return false ;
      }

      public override GXWebForm GetForm( )
      {
         return Form ;
      }

      public override string GetSelfLink( )
      {
         return formatLink("wallet.registered.smartgroup", new object[] {UrlEncode(AV9groupId.ToString())}, new string[] {"groupId"})  ;
      }

      public override string GetPgmname( )
      {
         return "Wallet.registered.SmartGroup" ;
      }

      public override string GetPgmdesc( )
      {
         return "Smart Group" ;
      }

      protected void WB1G0( )
      {
         if ( context.isAjaxRequest( ) )
         {
            disableOutput();
         }
         if ( ! wbLoad )
         {
            if ( nGXWrapped == 1 )
            {
               RenderHtmlHeaders( ) ;
               RenderHtmlOpenForm( ) ;
            }
            GxWebStd.gx_msg_list( context, "", context.GX_msglist.DisplayMode, "", "", "", "false");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "Section", "start", "top", " "+"data-gx-base-lib=\"none\""+" "+"data-abstract-form"+" ", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, divMaintable_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+cmbavCtlgrouptype_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, cmbavCtlgrouptype_Internalname, "Group Type", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 8,'',false,'',0)\"";
            /* ComboBox */
            GxWebStd.gx_combobox_ctrl1( context, cmbavCtlgrouptype, cmbavCtlgrouptype_Internalname, StringUtil.Trim( StringUtil.Str( (decimal)(AV10groupView.gxTpr_Grouptype), 4, 0)), 1, cmbavCtlgrouptype_Jsonclick, 0, "'"+""+"'"+",false,"+"'"+""+"'", "int", "", 1, cmbavCtlgrouptype.Enabled, 0, 0, 0, "em", 0, "", "", "Attribute", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,8);\"", "", true, 0, "HLP_Wallet/registered/SmartGroup.htm");
            cmbavCtlgrouptype.CurrentValue = StringUtil.Trim( StringUtil.Str( (decimal)(AV10groupView.gxTpr_Grouptype), 4, 0));
            AssignProp("", false, cmbavCtlgrouptype_Internalname, "Values", (string)(cmbavCtlgrouptype.ToJavascriptSource()), true);
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavCtlgroupname_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavCtlgroupname_Internalname, "Name", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 12,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavCtlgroupname_Internalname, StringUtil.RTrim( AV10groupView.gxTpr_Groupname), StringUtil.RTrim( context.localUtil.Format( AV10groupView.gxTpr_Groupname, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,12);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavCtlgroupname_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtavCtlgroupname_Enabled, 0, "text", "", 80, "chr", 1, "row", 80, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Wallet/registered/SmartGroup.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+chkavCtlamigroupowner_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, chkavCtlamigroupowner_Internalname, "I am group Owner", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Check box */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 17,'',false,'',0)\"";
            ClassString = "Attribute";
            StyleString = "";
            GxWebStd.gx_checkbox_ctrl( context, chkavCtlamigroupowner_Internalname, StringUtil.BoolToStr( AV10groupView.gxTpr_Amigroupowner), "", "I am group Owner", 1, chkavCtlamigroupowner.Enabled, "true", "", StyleString, ClassString, "", "", TempTags+" onclick="+"\"gx.fn.checkboxClick(17, this, 'true', 'false',"+"''"+");"+"gx.evt.onchange(this, event);\""+" onblur=\""+""+";gx.evt.onblur(this,17);\"");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+chkavCtlisactive_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, chkavCtlisactive_Internalname, "is Active", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Check box */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 21,'',false,'',0)\"";
            ClassString = "Attribute";
            StyleString = "";
            GxWebStd.gx_checkbox_ctrl( context, chkavCtlisactive_Internalname, StringUtil.BoolToStr( AV10groupView.gxTpr_Isactive), "", "is Active", 1, chkavCtlisactive.Enabled, "true", "", StyleString, ClassString, "", "", TempTags+" onclick="+"\"gx.fn.checkboxClick(21, this, 'true', 'false',"+"''"+");"+"gx.evt.onchange(this, event);\""+" onblur=\""+""+";gx.evt.onblur(this,21);\"");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* User Defined Control */
            ucTabs.SetProperty("PageCount", Tabs_Pagecount);
            ucTabs.SetProperty("Class", Tabs_Class);
            ucTabs.SetProperty("HistoryManagement", Tabs_Historymanagement);
            ucTabs.Render(context, "basictab", Tabs_Internalname, "TABSContainer");
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"title1"+"\" style=\"display:none;\">") ;
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblGropuinfo_title_Internalname, "Group Info", "", "", lblGropuinfo_title_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_Wallet/registered/SmartGroup.htm");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "Section", "start", "top", "", "display:none;", "div");
            context.WriteHtmlText( "GropuInfo") ;
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"panel1"+"\" style=\"display:none;\">") ;
            /* Div Control */
            GxWebStd.gx_div_start( context, divTabpage1table_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            if ( ! isFullAjaxMode( ) )
            {
               /* WebComponent */
               GxWebStd.gx_hidden_field( context, "W0032"+"", StringUtil.RTrim( WebComp_Comp_grouptype_Component));
               context.WriteHtmlText( "<div") ;
               GxWebStd.ClassAttribute( context, "gxwebcomponent");
               context.WriteHtmlText( " id=\""+"gxHTMLWrpW0032"+""+"\""+"") ;
               context.WriteHtmlText( ">") ;
               if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
               {
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_grouptype), StringUtil.Lower( WebComp_Comp_grouptype_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                  }
                  WebComp_Comp_grouptype.componentdraw();
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_grouptype), StringUtil.Lower( WebComp_Comp_grouptype_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               context.WriteHtmlText( "</div>") ;
            }
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"title2"+"\" style=\"display:none;\">") ;
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblWalletbalance_title_Internalname, "Wallet Balance", "", "", lblWalletbalance_title_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_Wallet/registered/SmartGroup.htm");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "Section", "start", "top", "", "display:none;", "div");
            context.WriteHtmlText( "WalletBalance") ;
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"panel2"+"\" style=\"display:none;\">") ;
            /* Div Control */
            GxWebStd.gx_div_start( context, divTabpage2table_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            if ( ! isFullAjaxMode( ) )
            {
               /* WebComponent */
               GxWebStd.gx_hidden_field( context, "W0040"+"", StringUtil.RTrim( WebComp_Comp_walletbalance_Component));
               context.WriteHtmlText( "<div") ;
               GxWebStd.ClassAttribute( context, "gxwebcomponent");
               context.WriteHtmlText( " id=\""+"gxHTMLWrpW0040"+""+"\""+"") ;
               context.WriteHtmlText( ">") ;
               if ( StringUtil.Len( WebComp_Comp_walletbalance_Component) != 0 )
               {
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_walletbalance), StringUtil.Lower( WebComp_Comp_walletbalance_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0040"+"");
                  }
                  WebComp_Comp_walletbalance.componentdraw();
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_walletbalance), StringUtil.Lower( WebComp_Comp_walletbalance_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               context.WriteHtmlText( "</div>") ;
            }
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"title3"+"\" style=\"display:none;\">") ;
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblSignatures_title_Internalname, "Signatures", "", "", lblSignatures_title_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_Wallet/registered/SmartGroup.htm");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "Section", "start", "top", "", "display:none;", "div");
            context.WriteHtmlText( "Signatures") ;
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"panel3"+"\" style=\"display:none;\">") ;
            /* Div Control */
            GxWebStd.gx_div_start( context, divTabpage1table1_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            if ( ! isFullAjaxMode( ) )
            {
               /* WebComponent */
               GxWebStd.gx_hidden_field( context, "W0048"+"", StringUtil.RTrim( WebComp_Comp_signatures_Component));
               context.WriteHtmlText( "<div") ;
               GxWebStd.ClassAttribute( context, "gxwebcomponent");
               context.WriteHtmlText( " id=\""+"gxHTMLWrpW0048"+""+"\""+"") ;
               context.WriteHtmlText( ">") ;
               if ( StringUtil.Len( WebComp_Comp_signatures_Component) != 0 )
               {
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_signatures), StringUtil.Lower( WebComp_Comp_signatures_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0048"+"");
                  }
                  WebComp_Comp_signatures.componentdraw();
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_signatures), StringUtil.Lower( WebComp_Comp_signatures_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               context.WriteHtmlText( "</div>") ;
            }
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"title4"+"\" style=\"display:none;\">") ;
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblBountywallet_title_Internalname, "Bounty Wallet", "", "", lblBountywallet_title_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_Wallet/registered/SmartGroup.htm");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "Section", "start", "top", "", "display:none;", "div");
            context.WriteHtmlText( "BountyWallet") ;
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"panel4"+"\" style=\"display:none;\">") ;
            /* Div Control */
            GxWebStd.gx_div_start( context, divTabpage1table2_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            if ( ! isFullAjaxMode( ) )
            {
               /* WebComponent */
               GxWebStd.gx_hidden_field( context, "W0056"+"", StringUtil.RTrim( WebComp_Comp_bountywallet_Component));
               context.WriteHtmlText( "<div") ;
               GxWebStd.ClassAttribute( context, "gxwebcomponent");
               context.WriteHtmlText( " id=\""+"gxHTMLWrpW0056"+""+"\""+"") ;
               context.WriteHtmlText( ">") ;
               if ( StringUtil.Len( WebComp_Comp_bountywallet_Component) != 0 )
               {
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_bountywallet), StringUtil.Lower( WebComp_Comp_bountywallet_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0056"+"");
                  }
                  WebComp_Comp_bountywallet.componentdraw();
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_bountywallet), StringUtil.Lower( WebComp_Comp_bountywallet_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               context.WriteHtmlText( "</div>") ;
            }
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"title5"+"\" style=\"display:none;\">") ;
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblPasswords_title_Internalname, "Passwords", "", "", lblPasswords_title_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_Wallet/registered/SmartGroup.htm");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "Section", "start", "top", "", "display:none;", "div");
            context.WriteHtmlText( "Passwords") ;
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"panel5"+"\" style=\"display:none;\">") ;
            /* Div Control */
            GxWebStd.gx_div_start( context, divTabpage1table3_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            if ( ! isFullAjaxMode( ) )
            {
               /* WebComponent */
               GxWebStd.gx_hidden_field( context, "W0064"+"", StringUtil.RTrim( WebComp_Comp_passwords_Component));
               context.WriteHtmlText( "<div") ;
               GxWebStd.ClassAttribute( context, "gxwebcomponent");
               context.WriteHtmlText( " id=\""+"gxHTMLWrpW0064"+""+"\""+"") ;
               context.WriteHtmlText( ">") ;
               if ( StringUtil.Len( WebComp_Comp_passwords_Component) != 0 )
               {
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_passwords), StringUtil.Lower( WebComp_Comp_passwords_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0064"+"");
                  }
                  WebComp_Comp_passwords.componentdraw();
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_passwords), StringUtil.Lower( WebComp_Comp_passwords_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               context.WriteHtmlText( "</div>") ;
            }
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"title6"+"\" style=\"display:none;\">") ;
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTags_title_Internalname, "Tags", "", "", lblTags_title_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_Wallet/registered/SmartGroup.htm");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "Section", "start", "top", "", "display:none;", "div");
            context.WriteHtmlText( "Tags") ;
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"panel6"+"\" style=\"display:none;\">") ;
            /* Div Control */
            GxWebStd.gx_div_start( context, divTabpage1table4_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            if ( ! isFullAjaxMode( ) )
            {
               /* WebComponent */
               GxWebStd.gx_hidden_field( context, "W0072"+"", StringUtil.RTrim( WebComp_Comp_tags_Component));
               context.WriteHtmlText( "<div") ;
               GxWebStd.ClassAttribute( context, "gxwebcomponent");
               context.WriteHtmlText( " id=\""+"gxHTMLWrpW0072"+""+"\""+"") ;
               context.WriteHtmlText( ">") ;
               if ( StringUtil.Len( WebComp_Comp_tags_Component) != 0 )
               {
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_tags), StringUtil.Lower( WebComp_Comp_tags_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0072"+"");
                  }
                  WebComp_Comp_tags.componentdraw();
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_tags), StringUtil.Lower( WebComp_Comp_tags_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               context.WriteHtmlText( "</div>") ;
            }
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"title7"+"\" style=\"display:none;\">") ;
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblGroupaddresses_title_Internalname, "Addresses", "", "", lblGroupaddresses_title_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_Wallet/registered/SmartGroup.htm");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "Section", "start", "top", "", "display:none;", "div");
            context.WriteHtmlText( "GroupAddresses") ;
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"panel7"+"\" style=\"display:none;\">") ;
            /* Div Control */
            GxWebStd.gx_div_start( context, divTabpage1table5_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            if ( ! isFullAjaxMode( ) )
            {
               /* WebComponent */
               GxWebStd.gx_hidden_field( context, "W0080"+"", StringUtil.RTrim( WebComp_Comp_groupaddresses_Component));
               context.WriteHtmlText( "<div") ;
               GxWebStd.ClassAttribute( context, "gxwebcomponent");
               context.WriteHtmlText( " id=\""+"gxHTMLWrpW0080"+""+"\""+"") ;
               context.WriteHtmlText( ">") ;
               if ( StringUtil.Len( WebComp_Comp_groupaddresses_Component) != 0 )
               {
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_groupaddresses), StringUtil.Lower( WebComp_Comp_groupaddresses_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0080"+"");
                  }
                  WebComp_Comp_groupaddresses.componentdraw();
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_groupaddresses), StringUtil.Lower( WebComp_Comp_groupaddresses_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               context.WriteHtmlText( "</div>") ;
            }
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"title8"+"\" style=\"display:none;\">") ;
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblGrouppaymentrequests_title_Internalname, "Payment Requests", "", "", lblGrouppaymentrequests_title_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_Wallet/registered/SmartGroup.htm");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "Section", "start", "top", "", "display:none;", "div");
            context.WriteHtmlText( "GroupPaymentRequests") ;
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"panel8"+"\" style=\"display:none;\">") ;
            /* Div Control */
            GxWebStd.gx_div_start( context, divTabpage1table6_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            if ( ! isFullAjaxMode( ) )
            {
               /* WebComponent */
               GxWebStd.gx_hidden_field( context, "W0088"+"", StringUtil.RTrim( WebComp_Comp_grouppaymentrequests_Component));
               context.WriteHtmlText( "<div") ;
               GxWebStd.ClassAttribute( context, "gxwebcomponent");
               context.WriteHtmlText( " id=\""+"gxHTMLWrpW0088"+""+"\""+"") ;
               context.WriteHtmlText( ">") ;
               if ( StringUtil.Len( WebComp_Comp_grouppaymentrequests_Component) != 0 )
               {
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_grouppaymentrequests), StringUtil.Lower( WebComp_Comp_grouppaymentrequests_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0088"+"");
                  }
                  WebComp_Comp_grouppaymentrequests.componentdraw();
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_grouppaymentrequests), StringUtil.Lower( WebComp_Comp_grouppaymentrequests_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               context.WriteHtmlText( "</div>") ;
            }
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"title9"+"\" style=\"display:none;\">") ;
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblGrouptransactions_title_Internalname, "Transactions", "", "", lblGrouptransactions_title_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_Wallet/registered/SmartGroup.htm");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "Section", "start", "top", "", "display:none;", "div");
            context.WriteHtmlText( "GroupTransactions") ;
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"panel9"+"\" style=\"display:none;\">") ;
            /* Div Control */
            GxWebStd.gx_div_start( context, divTabpage1table7_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            if ( ! isFullAjaxMode( ) )
            {
               /* WebComponent */
               GxWebStd.gx_hidden_field( context, "W0096"+"", StringUtil.RTrim( WebComp_Comp_grouptransactions_Component));
               context.WriteHtmlText( "<div") ;
               GxWebStd.ClassAttribute( context, "gxwebcomponent");
               context.WriteHtmlText( " id=\""+"gxHTMLWrpW0096"+""+"\""+"") ;
               context.WriteHtmlText( ">") ;
               if ( StringUtil.Len( WebComp_Comp_grouptransactions_Component) != 0 )
               {
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_grouptransactions), StringUtil.Lower( WebComp_Comp_grouptransactions_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0096"+"");
                  }
                  WebComp_Comp_grouptransactions.componentdraw();
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_grouptransactions), StringUtil.Lower( WebComp_Comp_grouptransactions_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               context.WriteHtmlText( "</div>") ;
            }
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"title10"+"\" style=\"display:none;\">") ;
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblGroupchattab_title_Internalname, "Chat", "", "", lblGroupchattab_title_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_Wallet/registered/SmartGroup.htm");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "Section", "start", "top", "", "display:none;", "div");
            context.WriteHtmlText( "GroupChatTab") ;
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            context.WriteHtmlText( "<div class=\"gx_usercontrol_child\" id=\""+"TABSContainer"+"panel10"+"\" style=\"display:none;\">") ;
            /* Div Control */
            GxWebStd.gx_div_start( context, divTabpage1table8_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            if ( ! isFullAjaxMode( ) )
            {
               /* WebComponent */
               GxWebStd.gx_hidden_field( context, "W0104"+"", StringUtil.RTrim( WebComp_Comp_groupchat_Component));
               context.WriteHtmlText( "<div") ;
               GxWebStd.ClassAttribute( context, "gxwebcomponent");
               context.WriteHtmlText( " id=\""+"gxHTMLWrpW0104"+""+"\""+"") ;
               context.WriteHtmlText( ">") ;
               if ( StringUtil.Len( WebComp_Comp_groupchat_Component) != 0 )
               {
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_groupchat), StringUtil.Lower( WebComp_Comp_groupchat_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0104"+"");
                  }
                  WebComp_Comp_groupchat.componentdraw();
                  if ( StringUtil.StrCmp(StringUtil.Lower( OldComp_groupchat), StringUtil.Lower( WebComp_Comp_groupchat_Component)) != 0 )
                  {
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               context.WriteHtmlText( "</div>") ;
            }
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</div>") ;
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
         }
         wbLoad = true;
      }

      protected void START1G2( )
      {
         wbLoad = false;
         wbEnd = 0;
         wbStart = 0;
         if ( ! context.isSpaRequest( ) )
         {
            if ( context.ExposeMetadata( ) )
            {
               Form.Meta.addItem("generator", "GeneXus .NET 18_0_16-189595", 0) ;
            }
         }
         Form.Meta.addItem("description", "Smart Group", 0) ;
         context.wjLoc = "";
         context.nUserReturn = 0;
         context.wbHandled = 0;
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
         }
         wbErr = false;
         STRUP1G0( ) ;
      }

      protected void WS1G2( )
      {
         START1G2( ) ;
         EVT1G2( ) ;
      }

      protected void EVT1G2( )
      {
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
            if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) && ! wbErr )
            {
               /* Read Web Panel buttons. */
               sEvt = cgiGet( "_EventName");
               EvtGridId = cgiGet( "_EventGridId");
               EvtRowId = cgiGet( "_EventRowId");
               if ( StringUtil.Len( sEvt) > 0 )
               {
                  sEvtType = StringUtil.Left( sEvt, 1);
                  sEvt = StringUtil.Right( sEvt, (short)(StringUtil.Len( sEvt)-1));
                  if ( StringUtil.StrCmp(sEvtType, "M") != 0 )
                  {
                     if ( StringUtil.StrCmp(sEvtType, "E") == 0 )
                     {
                        sEvtType = StringUtil.Right( sEvt, 1);
                        if ( StringUtil.StrCmp(sEvtType, ".") == 0 )
                        {
                           sEvt = StringUtil.Left( sEvt, (short)(StringUtil.Len( sEvt)-1));
                           if ( StringUtil.StrCmp(sEvt, "RFR") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                           }
                           else if ( StringUtil.StrCmp(sEvt, "REFRESH") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: Refresh */
                              E111G2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "GLOBALEVENTS.REFRESHSMARTGROUP") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              E121G2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "LOAD") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: Load */
                              E131G2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "ENTER") == 0 )
                           {
                              context.wbHandled = 1;
                              if ( ! wbErr )
                              {
                                 Rfr0gs = false;
                                 if ( ! Rfr0gs )
                                 {
                                 }
                                 dynload_actions( ) ;
                              }
                              /* No code required for Cancel button. It is implemented as the Reset button. */
                           }
                           else if ( StringUtil.StrCmp(sEvt, "LSCR") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              dynload_actions( ) ;
                           }
                        }
                        else
                        {
                        }
                     }
                     else if ( StringUtil.StrCmp(sEvtType, "W") == 0 )
                     {
                        sEvtType = StringUtil.Left( sEvt, 4);
                        sEvt = StringUtil.Right( sEvt, (short)(StringUtil.Len( sEvt)-4));
                        nCmpId = (short)(Math.Round(NumberUtil.Val( sEvtType, "."), 18, MidpointRounding.ToEven));
                        if ( nCmpId == 32 )
                        {
                           OldComp_grouptype = cgiGet( "W0032");
                           if ( ( StringUtil.Len( OldComp_grouptype) == 0 ) || ( StringUtil.StrCmp(OldComp_grouptype, WebComp_Comp_grouptype_Component) != 0 ) )
                           {
                              WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", OldComp_grouptype, new Object[] {context} );
                              WebComp_Comp_grouptype.ComponentInit();
                              WebComp_Comp_grouptype.Name = "OldComp_grouptype";
                              WebComp_Comp_grouptype_Component = OldComp_grouptype;
                           }
                           if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
                           {
                              WebComp_Comp_grouptype.componentprocess("W0032", "", sEvt);
                           }
                           WebComp_Comp_grouptype_Component = OldComp_grouptype;
                        }
                        else if ( nCmpId == 40 )
                        {
                           OldComp_walletbalance = cgiGet( "W0040");
                           if ( ( StringUtil.Len( OldComp_walletbalance) == 0 ) || ( StringUtil.StrCmp(OldComp_walletbalance, WebComp_Comp_walletbalance_Component) != 0 ) )
                           {
                              WebComp_Comp_walletbalance = getWebComponent(GetType(), "GeneXus.Programs", OldComp_walletbalance, new Object[] {context} );
                              WebComp_Comp_walletbalance.ComponentInit();
                              WebComp_Comp_walletbalance.Name = "OldComp_walletbalance";
                              WebComp_Comp_walletbalance_Component = OldComp_walletbalance;
                           }
                           if ( StringUtil.Len( WebComp_Comp_walletbalance_Component) != 0 )
                           {
                              WebComp_Comp_walletbalance.componentprocess("W0040", "", sEvt);
                           }
                           WebComp_Comp_walletbalance_Component = OldComp_walletbalance;
                        }
                        else if ( nCmpId == 48 )
                        {
                           OldComp_signatures = cgiGet( "W0048");
                           if ( ( StringUtil.Len( OldComp_signatures) == 0 ) || ( StringUtil.StrCmp(OldComp_signatures, WebComp_Comp_signatures_Component) != 0 ) )
                           {
                              WebComp_Comp_signatures = getWebComponent(GetType(), "GeneXus.Programs", OldComp_signatures, new Object[] {context} );
                              WebComp_Comp_signatures.ComponentInit();
                              WebComp_Comp_signatures.Name = "OldComp_signatures";
                              WebComp_Comp_signatures_Component = OldComp_signatures;
                           }
                           if ( StringUtil.Len( WebComp_Comp_signatures_Component) != 0 )
                           {
                              WebComp_Comp_signatures.componentprocess("W0048", "", sEvt);
                           }
                           WebComp_Comp_signatures_Component = OldComp_signatures;
                        }
                        else if ( nCmpId == 56 )
                        {
                           OldComp_bountywallet = cgiGet( "W0056");
                           if ( ( StringUtil.Len( OldComp_bountywallet) == 0 ) || ( StringUtil.StrCmp(OldComp_bountywallet, WebComp_Comp_bountywallet_Component) != 0 ) )
                           {
                              WebComp_Comp_bountywallet = getWebComponent(GetType(), "GeneXus.Programs", OldComp_bountywallet, new Object[] {context} );
                              WebComp_Comp_bountywallet.ComponentInit();
                              WebComp_Comp_bountywallet.Name = "OldComp_bountywallet";
                              WebComp_Comp_bountywallet_Component = OldComp_bountywallet;
                           }
                           if ( StringUtil.Len( WebComp_Comp_bountywallet_Component) != 0 )
                           {
                              WebComp_Comp_bountywallet.componentprocess("W0056", "", sEvt);
                           }
                           WebComp_Comp_bountywallet_Component = OldComp_bountywallet;
                        }
                        else if ( nCmpId == 64 )
                        {
                           OldComp_passwords = cgiGet( "W0064");
                           if ( ( StringUtil.Len( OldComp_passwords) == 0 ) || ( StringUtil.StrCmp(OldComp_passwords, WebComp_Comp_passwords_Component) != 0 ) )
                           {
                              WebComp_Comp_passwords = getWebComponent(GetType(), "GeneXus.Programs", OldComp_passwords, new Object[] {context} );
                              WebComp_Comp_passwords.ComponentInit();
                              WebComp_Comp_passwords.Name = "OldComp_passwords";
                              WebComp_Comp_passwords_Component = OldComp_passwords;
                           }
                           if ( StringUtil.Len( WebComp_Comp_passwords_Component) != 0 )
                           {
                              WebComp_Comp_passwords.componentprocess("W0064", "", sEvt);
                           }
                           WebComp_Comp_passwords_Component = OldComp_passwords;
                        }
                        else if ( nCmpId == 72 )
                        {
                           OldComp_tags = cgiGet( "W0072");
                           if ( ( StringUtil.Len( OldComp_tags) == 0 ) || ( StringUtil.StrCmp(OldComp_tags, WebComp_Comp_tags_Component) != 0 ) )
                           {
                              WebComp_Comp_tags = getWebComponent(GetType(), "GeneXus.Programs", OldComp_tags, new Object[] {context} );
                              WebComp_Comp_tags.ComponentInit();
                              WebComp_Comp_tags.Name = "OldComp_tags";
                              WebComp_Comp_tags_Component = OldComp_tags;
                           }
                           if ( StringUtil.Len( WebComp_Comp_tags_Component) != 0 )
                           {
                              WebComp_Comp_tags.componentprocess("W0072", "", sEvt);
                           }
                           WebComp_Comp_tags_Component = OldComp_tags;
                        }
                        else if ( nCmpId == 80 )
                        {
                           OldComp_groupaddresses = cgiGet( "W0080");
                           if ( ( StringUtil.Len( OldComp_groupaddresses) == 0 ) || ( StringUtil.StrCmp(OldComp_groupaddresses, WebComp_Comp_groupaddresses_Component) != 0 ) )
                           {
                              WebComp_Comp_groupaddresses = getWebComponent(GetType(), "GeneXus.Programs", OldComp_groupaddresses, new Object[] {context} );
                              WebComp_Comp_groupaddresses.ComponentInit();
                              WebComp_Comp_groupaddresses.Name = "OldComp_groupaddresses";
                              WebComp_Comp_groupaddresses_Component = OldComp_groupaddresses;
                           }
                           if ( StringUtil.Len( WebComp_Comp_groupaddresses_Component) != 0 )
                           {
                              WebComp_Comp_groupaddresses.componentprocess("W0080", "", sEvt);
                           }
                           WebComp_Comp_groupaddresses_Component = OldComp_groupaddresses;
                        }
                        else if ( nCmpId == 88 )
                        {
                           OldComp_grouppaymentrequests = cgiGet( "W0088");
                           if ( ( StringUtil.Len( OldComp_grouppaymentrequests) == 0 ) || ( StringUtil.StrCmp(OldComp_grouppaymentrequests, WebComp_Comp_grouppaymentrequests_Component) != 0 ) )
                           {
                              WebComp_Comp_grouppaymentrequests = getWebComponent(GetType(), "GeneXus.Programs", OldComp_grouppaymentrequests, new Object[] {context} );
                              WebComp_Comp_grouppaymentrequests.ComponentInit();
                              WebComp_Comp_grouppaymentrequests.Name = "OldComp_grouppaymentrequests";
                              WebComp_Comp_grouppaymentrequests_Component = OldComp_grouppaymentrequests;
                           }
                           if ( StringUtil.Len( WebComp_Comp_grouppaymentrequests_Component) != 0 )
                           {
                              WebComp_Comp_grouppaymentrequests.componentprocess("W0088", "", sEvt);
                           }
                           WebComp_Comp_grouppaymentrequests_Component = OldComp_grouppaymentrequests;
                        }
                        else if ( nCmpId == 96 )
                        {
                           OldComp_grouptransactions = cgiGet( "W0096");
                           if ( ( StringUtil.Len( OldComp_grouptransactions) == 0 ) || ( StringUtil.StrCmp(OldComp_grouptransactions, WebComp_Comp_grouptransactions_Component) != 0 ) )
                           {
                              WebComp_Comp_grouptransactions = getWebComponent(GetType(), "GeneXus.Programs", OldComp_grouptransactions, new Object[] {context} );
                              WebComp_Comp_grouptransactions.ComponentInit();
                              WebComp_Comp_grouptransactions.Name = "OldComp_grouptransactions";
                              WebComp_Comp_grouptransactions_Component = OldComp_grouptransactions;
                           }
                           if ( StringUtil.Len( WebComp_Comp_grouptransactions_Component) != 0 )
                           {
                              WebComp_Comp_grouptransactions.componentprocess("W0096", "", sEvt);
                           }
                           WebComp_Comp_grouptransactions_Component = OldComp_grouptransactions;
                        }
                        else if ( nCmpId == 104 )
                        {
                           OldComp_groupchat = cgiGet( "W0104");
                           if ( ( StringUtil.Len( OldComp_groupchat) == 0 ) || ( StringUtil.StrCmp(OldComp_groupchat, WebComp_Comp_groupchat_Component) != 0 ) )
                           {
                              WebComp_Comp_groupchat = getWebComponent(GetType(), "GeneXus.Programs", OldComp_groupchat, new Object[] {context} );
                              WebComp_Comp_groupchat.ComponentInit();
                              WebComp_Comp_groupchat.Name = "OldComp_groupchat";
                              WebComp_Comp_groupchat_Component = OldComp_groupchat;
                           }
                           if ( StringUtil.Len( WebComp_Comp_groupchat_Component) != 0 )
                           {
                              WebComp_Comp_groupchat.componentprocess("W0104", "", sEvt);
                           }
                           WebComp_Comp_groupchat_Component = OldComp_groupchat;
                        }
                     }
                     context.wbHandled = 1;
                  }
               }
            }
         }
      }

      protected void WE1G2( )
      {
         if ( ! GxWebStd.gx_redirect( context) )
         {
            Rfr0gs = true;
            Refresh( ) ;
            if ( ! GxWebStd.gx_redirect( context) )
            {
               if ( nGXWrapped == 1 )
               {
                  RenderHtmlCloseForm( ) ;
               }
            }
         }
      }

      protected void PA1G2( )
      {
         if ( nDonePA == 0 )
         {
            if ( String.IsNullOrEmpty(StringUtil.RTrim( context.GetCookie( "GX_SESSION_ID"))) )
            {
               gxcookieaux = context.SetCookie( "GX_SESSION_ID", Encrypt64( Crypto.GetEncryptionKey( ), Crypto.GetServerKey( )), "", (DateTime)(DateTime.MinValue), "", (short)(context.GetHttpSecure( )));
            }
            GXKey = Decrypt64( context.GetCookie( "GX_SESSION_ID"), Crypto.GetServerKey( ));
            toggleJsOutput = isJsOutputEnabled( );
            if ( context.isSpaRequest( ) )
            {
               disableJsOutput();
            }
            init_web_controls( ) ;
            if ( toggleJsOutput )
            {
               if ( context.isSpaRequest( ) )
               {
                  enableJsOutput();
               }
            }
            if ( ! context.isAjaxRequest( ) )
            {
               GX_FocusControl = cmbavCtlgrouptype_Internalname;
               AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
            }
            nDonePA = 1;
         }
      }

      protected void dynload_actions( )
      {
         /* End function dynload_actions */
      }

      protected void send_integrity_hashes( )
      {
      }

      protected void clear_multi_value_controls( )
      {
         if ( context.isAjaxRequest( ) )
         {
            dynload_actions( ) ;
            before_start_formulas( ) ;
         }
      }

      protected void fix_multi_value_controls( )
      {
         if ( cmbavCtlgrouptype.ItemCount > 0 )
         {
            AV10groupView.gxTpr_Grouptype = (short)(Math.Round(NumberUtil.Val( cmbavCtlgrouptype.getValidValue(StringUtil.Trim( StringUtil.Str( (decimal)(AV10groupView.gxTpr_Grouptype), 4, 0))), "."), 18, MidpointRounding.ToEven));
         }
         if ( context.isAjaxRequest( ) )
         {
            cmbavCtlgrouptype.CurrentValue = StringUtil.Trim( StringUtil.Str( (decimal)(AV10groupView.gxTpr_Grouptype), 4, 0));
            AssignProp("", false, cmbavCtlgrouptype_Internalname, "Values", cmbavCtlgrouptype.ToJavascriptSource(), true);
         }
      }

      public void Refresh( )
      {
         send_integrity_hashes( ) ;
         RF1G2( ) ;
         if ( isFullAjaxMode( ) )
         {
            send_integrity_footer_hashes( ) ;
         }
      }

      protected void initialize_formulas( )
      {
         /* GeneXus formulas. */
         cmbavCtlgrouptype.Enabled = 0;
         AssignProp("", false, cmbavCtlgrouptype_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(cmbavCtlgrouptype.Enabled), 5, 0), true);
         edtavCtlgroupname_Enabled = 0;
         AssignProp("", false, edtavCtlgroupname_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtavCtlgroupname_Enabled), 5, 0), true);
         chkavCtlamigroupowner.Enabled = 0;
         AssignProp("", false, chkavCtlamigroupowner_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(chkavCtlamigroupowner.Enabled), 5, 0), true);
         chkavCtlisactive.Enabled = 0;
         AssignProp("", false, chkavCtlisactive_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(chkavCtlisactive.Enabled), 5, 0), true);
      }

      protected void RF1G2( )
      {
         initialize_formulas( ) ;
         clear_multi_value_controls( ) ;
         /* Execute user event: Refresh */
         E111G2 ();
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            if ( 1 != 0 )
            {
               if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
               {
                  WebComp_Comp_grouptype.componentstart();
               }
            }
         }
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            if ( 1 != 0 )
            {
               if ( StringUtil.Len( WebComp_Comp_walletbalance_Component) != 0 )
               {
                  WebComp_Comp_walletbalance.componentstart();
               }
            }
         }
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            if ( 1 != 0 )
            {
               if ( StringUtil.Len( WebComp_Comp_signatures_Component) != 0 )
               {
                  WebComp_Comp_signatures.componentstart();
               }
            }
         }
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            if ( 1 != 0 )
            {
               if ( StringUtil.Len( WebComp_Comp_bountywallet_Component) != 0 )
               {
                  WebComp_Comp_bountywallet.componentstart();
               }
            }
         }
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            if ( 1 != 0 )
            {
               if ( StringUtil.Len( WebComp_Comp_passwords_Component) != 0 )
               {
                  WebComp_Comp_passwords.componentstart();
               }
            }
         }
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            if ( 1 != 0 )
            {
               if ( StringUtil.Len( WebComp_Comp_tags_Component) != 0 )
               {
                  WebComp_Comp_tags.componentstart();
               }
            }
         }
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            if ( 1 != 0 )
            {
               if ( StringUtil.Len( WebComp_Comp_groupaddresses_Component) != 0 )
               {
                  WebComp_Comp_groupaddresses.componentstart();
               }
            }
         }
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            if ( 1 != 0 )
            {
               if ( StringUtil.Len( WebComp_Comp_grouppaymentrequests_Component) != 0 )
               {
                  WebComp_Comp_grouppaymentrequests.componentstart();
               }
            }
         }
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            if ( 1 != 0 )
            {
               if ( StringUtil.Len( WebComp_Comp_grouptransactions_Component) != 0 )
               {
                  WebComp_Comp_grouptransactions.componentstart();
               }
            }
         }
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            if ( 1 != 0 )
            {
               if ( StringUtil.Len( WebComp_Comp_groupchat_Component) != 0 )
               {
                  WebComp_Comp_groupchat.componentstart();
               }
            }
         }
         gxdyncontrolsrefreshing = true;
         fix_multi_value_controls( ) ;
         gxdyncontrolsrefreshing = false;
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            /* Execute user event: Load */
            E131G2 ();
            WB1G0( ) ;
         }
      }

      protected void send_integrity_lvl_hashes1G2( )
      {
      }

      protected void before_start_formulas( )
      {
         cmbavCtlgrouptype.Enabled = 0;
         AssignProp("", false, cmbavCtlgrouptype_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(cmbavCtlgrouptype.Enabled), 5, 0), true);
         edtavCtlgroupname_Enabled = 0;
         AssignProp("", false, edtavCtlgroupname_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtavCtlgroupname_Enabled), 5, 0), true);
         chkavCtlamigroupowner.Enabled = 0;
         AssignProp("", false, chkavCtlamigroupowner_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(chkavCtlamigroupowner.Enabled), 5, 0), true);
         chkavCtlisactive.Enabled = 0;
         AssignProp("", false, chkavCtlisactive_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(chkavCtlisactive.Enabled), 5, 0), true);
         fix_multi_value_controls( ) ;
      }

      protected void STRUP1G0( )
      {
         /* Before Start, stand alone formulas. */
         before_start_formulas( ) ;
         context.wbGlbDoneStart = 1;
         /* After Start, stand alone formulas. */
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
            /* Read saved SDTs. */
            ajax_req_read_hidden_sdt(cgiGet( "vGROUPVIEW"), AV10groupView);
            ajax_req_read_hidden_sdt(cgiGet( "Groupview"), AV10groupView);
            /* Read saved values. */
            AV11componentName = cgiGet( "vCOMPONENTNAME");
            Tabs_Activepagecontrolname = cgiGet( "TABS_Activepagecontrolname");
            Tabs_Pagecount = (int)(Math.Round(context.localUtil.CToN( cgiGet( "TABS_Pagecount"), ".", ","), 18, MidpointRounding.ToEven));
            Tabs_Class = cgiGet( "TABS_Class");
            Tabs_Historymanagement = StringUtil.StrToBool( cgiGet( "TABS_Historymanagement"));
            /* Read variables values. */
            cmbavCtlgrouptype.CurrentValue = cgiGet( cmbavCtlgrouptype_Internalname);
            AV10groupView.gxTpr_Grouptype = (short)(Math.Round(NumberUtil.Val( cgiGet( cmbavCtlgrouptype_Internalname), "."), 18, MidpointRounding.ToEven));
            AV10groupView.gxTpr_Groupname = cgiGet( edtavCtlgroupname_Internalname);
            AV10groupView.gxTpr_Amigroupowner = StringUtil.StrToBool( cgiGet( chkavCtlamigroupowner_Internalname));
            AV10groupView.gxTpr_Isactive = StringUtil.StrToBool( cgiGet( chkavCtlisactive_Internalname));
            /* Read subfile selected row values. */
            /* Read hidden variables. */
            GXKey = Decrypt64( context.GetCookie( "GX_SESSION_ID"), Crypto.GetServerKey( ));
            forbiddenHiddens = new GXProperties();
            forbiddenHiddens.Add("hshsalt", "hsh"+"SmartGroup");
            AV10groupView.gxTpr_Grouptype = (short)(Math.Round(NumberUtil.Val( cgiGet( cmbavCtlgrouptype_Internalname), "."), 18, MidpointRounding.ToEven));
            forbiddenHiddens.Add("GXV1", context.localUtil.Format( (decimal)(AV10groupView.gxTpr_Grouptype), "ZZZ9"));
            AV10groupView.gxTpr_Groupname = cgiGet( edtavCtlgroupname_Internalname);
            forbiddenHiddens.Add("GXV2", StringUtil.RTrim( context.localUtil.Format( AV10groupView.gxTpr_Groupname, "")));
            AV10groupView.gxTpr_Amigroupowner = StringUtil.StrToBool( cgiGet( chkavCtlamigroupowner_Internalname));
            forbiddenHiddens.Add("GXV3", StringUtil.BoolToStr( AV10groupView.gxTpr_Amigroupowner));
            AV10groupView.gxTpr_Isactive = StringUtil.StrToBool( cgiGet( chkavCtlisactive_Internalname));
            forbiddenHiddens.Add("GXV4", StringUtil.BoolToStr( AV10groupView.gxTpr_Isactive));
            hsh = cgiGet( "hsh");
            if ( ! GXUtil.CheckEncryptedHash( forbiddenHiddens.ToString(), hsh, GXKey) )
            {
               GXUtil.WriteLogError("wallet\\registered\\smartgroup:[ SecurityCheckFailed (403 Forbidden) value for]"+forbiddenHiddens.ToJSonString());
               GxWebError = 1;
               context.HttpContext.Response.StatusCode = 403;
               context.WriteHtmlText( "<title>403 Forbidden</title>") ;
               context.WriteHtmlText( "<h1>403 Forbidden</h1>") ;
               context.WriteHtmlText( "<p /><hr />") ;
               GXUtil.WriteLog("send_http_error_code " + 403.ToString());
               return  ;
            }
         }
         else
         {
            dynload_actions( ) ;
         }
      }

      protected void E111G2( )
      {
         /* Refresh Routine */
         returnInSub = false;
         GXt_SdtGroupListItem1 = AV10groupView;
         new GeneXus.Programs.wallet.registered.getgroupeditview(context ).execute( out  GXt_SdtGroupListItem1) ;
         AV10groupView = GXt_SdtGroupListItem1;
         if ( (Guid.Empty==AV10groupView.gxTpr_Groupid) )
         {
            this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)1});
            this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
            this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
            this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
            this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)5});
            this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)6});
            this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)7});
            this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)8});
            this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)9});
            this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)10});
            this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"warning",(string)"Invitation not accepted yet",(string)"Accept or decline the invitation in Smart Groups first"}, true);
            CallWebObject(formatLink("wallet.registered.smartgroups") );
            context.wjLocDisableFrm = 1;
         }
         else
         {
            if ( ( AV10groupView.gxTpr_Grouptype == 10 ) && AV10groupView.gxTpr_Amigroupowner )
            {
               /* Object Property */
               if ( true )
               {
                  bDynCreated_Comp_grouptype = true;
               }
               if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_grouptype_Component), StringUtil.Lower( "Wallet.registered.SmartGroupWalletBackup")) != 0 )
               {
                  WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.smartgroupwalletbackup", new Object[] {context} );
                  WebComp_Comp_grouptype.ComponentInit();
                  WebComp_Comp_grouptype.Name = "Wallet.registered.SmartGroupWalletBackup";
                  WebComp_Comp_grouptype_Component = "Wallet.registered.SmartGroupWalletBackup";
               }
               if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
               {
                  WebComp_Comp_grouptype.setjustcreated();
                  WebComp_Comp_grouptype.componentprepare(new Object[] {(string)"W0032",(string)""});
                  WebComp_Comp_grouptype.componentbind(new Object[] {});
               }
               if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_grouptype )
               {
                  context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                  WebComp_Comp_grouptype.componentdraw();
                  context.httpAjaxContext.ajax_rspEndCmp();
               }
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)5});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)6});
               if ( AV10groupView.gxTpr_Isactive )
               {
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_signatures = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_signatures_Component), StringUtil.Lower( "Wallet.registered.WalletBackupRestoreSignatures")) != 0 )
                  {
                     WebComp_Comp_signatures = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.walletbackuprestoresignatures", new Object[] {context} );
                     WebComp_Comp_signatures.ComponentInit();
                     WebComp_Comp_signatures.Name = "Wallet.registered.WalletBackupRestoreSignatures";
                     WebComp_Comp_signatures_Component = "Wallet.registered.WalletBackupRestoreSignatures";
                  }
                  if ( StringUtil.Len( WebComp_Comp_signatures_Component) != 0 )
                  {
                     WebComp_Comp_signatures.setjustcreated();
                     WebComp_Comp_signatures.componentprepare(new Object[] {(string)"W0048",(string)"",AV10groupView.gxTpr_Groupid});
                     WebComp_Comp_signatures.componentbind(new Object[] {(string)""});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_signatures )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0048"+"");
                     WebComp_Comp_signatures.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               else
               {
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
               }
            }
            else if ( ( AV10groupView.gxTpr_Grouptype == 10 ) && ! AV10groupView.gxTpr_Amigroupowner )
            {
               /* Object Property */
               if ( true )
               {
                  bDynCreated_Comp_grouptype = true;
               }
               if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_grouptype_Component), StringUtil.Lower( "Wallet.registered.SmartGroupWalletBackupNotOwner")) != 0 )
               {
                  WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.smartgroupwalletbackupnotowner", new Object[] {context} );
                  WebComp_Comp_grouptype.ComponentInit();
                  WebComp_Comp_grouptype.Name = "Wallet.registered.SmartGroupWalletBackupNotOwner";
                  WebComp_Comp_grouptype_Component = "Wallet.registered.SmartGroupWalletBackupNotOwner";
               }
               if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
               {
                  WebComp_Comp_grouptype.setjustcreated();
                  WebComp_Comp_grouptype.componentprepare(new Object[] {(string)"W0032",(string)""});
                  WebComp_Comp_grouptype.componentbind(new Object[] {});
               }
               if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_grouptype )
               {
                  context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                  WebComp_Comp_grouptype.componentdraw();
                  context.httpAjaxContext.ajax_rspEndCmp();
               }
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)5});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)6});
               if ( AV10groupView.gxTpr_Isactive )
               {
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_signatures = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_signatures_Component), StringUtil.Lower( "Wallet.registered.WalletBackupRestoreSignatures")) != 0 )
                  {
                     WebComp_Comp_signatures = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.walletbackuprestoresignatures", new Object[] {context} );
                     WebComp_Comp_signatures.ComponentInit();
                     WebComp_Comp_signatures.Name = "Wallet.registered.WalletBackupRestoreSignatures";
                     WebComp_Comp_signatures_Component = "Wallet.registered.WalletBackupRestoreSignatures";
                  }
                  if ( StringUtil.Len( WebComp_Comp_signatures_Component) != 0 )
                  {
                     WebComp_Comp_signatures.setjustcreated();
                     WebComp_Comp_signatures.componentprepare(new Object[] {(string)"W0048",(string)"",AV10groupView.gxTpr_Groupid});
                     WebComp_Comp_signatures.componentbind(new Object[] {(string)""});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_signatures )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0048"+"");
                     WebComp_Comp_signatures.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               else
               {
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
               }
            }
            else if ( ( ( ( AV10groupView.gxTpr_Grouptype == 30 ) || ( AV10groupView.gxTpr_Grouptype == 35 ) ) || ( AV10groupView.gxTpr_Grouptype == 60 ) || ( AV10groupView.gxTpr_Grouptype == 80 ) || ( AV10groupView.gxTpr_Grouptype == 90 ) ) && AV10groupView.gxTpr_Amigroupowner )
            {
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)5});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)6});
               /* Object Property */
               if ( true )
               {
                  bDynCreated_Comp_grouptype = true;
               }
               if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_grouptype_Component), StringUtil.Lower( "Wallet.registered.LegacyMultiSignature")) != 0 )
               {
                  WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.legacymultisignature", new Object[] {context} );
                  WebComp_Comp_grouptype.ComponentInit();
                  WebComp_Comp_grouptype.Name = "Wallet.registered.LegacyMultiSignature";
                  WebComp_Comp_grouptype_Component = "Wallet.registered.LegacyMultiSignature";
               }
               if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
               {
                  WebComp_Comp_grouptype.setjustcreated();
                  WebComp_Comp_grouptype.componentprepare(new Object[] {(string)"W0032",(string)""});
                  WebComp_Comp_grouptype.componentbind(new Object[] {});
               }
               if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_grouptype )
               {
                  context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                  WebComp_Comp_grouptype.componentdraw();
                  context.httpAjaxContext.ajax_rspEndCmp();
               }
               if ( ! AV10groupView.gxTpr_Isactive )
               {
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
               }
               else
               {
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_walletbalance = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_walletbalance_Component), StringUtil.Lower( "Wallet.registered.GroupWallet")) != 0 )
                  {
                     WebComp_Comp_walletbalance = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.groupwallet", new Object[] {context} );
                     WebComp_Comp_walletbalance.ComponentInit();
                     WebComp_Comp_walletbalance.Name = "Wallet.registered.GroupWallet";
                     WebComp_Comp_walletbalance_Component = "Wallet.registered.GroupWallet";
                  }
                  if ( StringUtil.Len( WebComp_Comp_walletbalance_Component) != 0 )
                  {
                     WebComp_Comp_walletbalance.setjustcreated();
                     WebComp_Comp_walletbalance.componentprepare(new Object[] {(string)"W0040",(string)"",AV10groupView.gxTpr_Groupid});
                     WebComp_Comp_walletbalance.componentbind(new Object[] {(string)""});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_walletbalance )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0040"+"");
                     WebComp_Comp_walletbalance.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
                  if ( ( AV10groupView.gxTpr_Grouptype == 80 ) || ( AV10groupView.gxTpr_Grouptype == 90 ) )
                  {
                     /* Object Property */
                     if ( true )
                     {
                        bDynCreated_Comp_signatures = true;
                     }
                     if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_signatures_Component), StringUtil.Lower( "Wallet.registered.MuSig2RoomsWC")) != 0 )
                     {
                        WebComp_Comp_signatures = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.musig2roomswc", new Object[] {context} );
                        WebComp_Comp_signatures.ComponentInit();
                        WebComp_Comp_signatures.Name = "Wallet.registered.MuSig2RoomsWC";
                        WebComp_Comp_signatures_Component = "Wallet.registered.MuSig2RoomsWC";
                     }
                     if ( StringUtil.Len( WebComp_Comp_signatures_Component) != 0 )
                     {
                        WebComp_Comp_signatures.setjustcreated();
                        WebComp_Comp_signatures.componentprepare(new Object[] {(string)"W0048",(string)"",AV10groupView.gxTpr_Groupid});
                        WebComp_Comp_signatures.componentbind(new Object[] {(string)""});
                     }
                     if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_signatures )
                     {
                        context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0048"+"");
                        WebComp_Comp_signatures.componentdraw();
                        context.httpAjaxContext.ajax_rspEndCmp();
                     }
                  }
                  else
                  {
                     /* Object Property */
                     if ( true )
                     {
                        bDynCreated_Comp_signatures = true;
                     }
                     if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_signatures_Component), StringUtil.Lower( "Wallet.registered.LegacyAllSignatures")) != 0 )
                     {
                        WebComp_Comp_signatures = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.legacyallsignatures", new Object[] {context} );
                        WebComp_Comp_signatures.ComponentInit();
                        WebComp_Comp_signatures.Name = "Wallet.registered.LegacyAllSignatures";
                        WebComp_Comp_signatures_Component = "Wallet.registered.LegacyAllSignatures";
                     }
                     if ( StringUtil.Len( WebComp_Comp_signatures_Component) != 0 )
                     {
                        WebComp_Comp_signatures.setjustcreated();
                        WebComp_Comp_signatures.componentprepare(new Object[] {(string)"W0048",(string)"",AV10groupView.gxTpr_Groupid});
                        WebComp_Comp_signatures.componentbind(new Object[] {(string)""});
                     }
                     if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_signatures )
                     {
                        context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0048"+"");
                        WebComp_Comp_signatures.componentdraw();
                        context.httpAjaxContext.ajax_rspEndCmp();
                     }
                  }
               }
            }
            else if ( ( ( ( AV10groupView.gxTpr_Grouptype == 30 ) || ( AV10groupView.gxTpr_Grouptype == 35 ) ) || ( AV10groupView.gxTpr_Grouptype == 60 ) || ( AV10groupView.gxTpr_Grouptype == 80 ) || ( AV10groupView.gxTpr_Grouptype == 90 ) ) && ! AV10groupView.gxTpr_Amigroupowner )
            {
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)5});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)6});
               /* Object Property */
               if ( true )
               {
                  bDynCreated_Comp_grouptype = true;
               }
               if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_grouptype_Component), StringUtil.Lower( "Wallet.registered.LegacyMultiSignatureNotOwner")) != 0 )
               {
                  WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.legacymultisignaturenotowner", new Object[] {context} );
                  WebComp_Comp_grouptype.ComponentInit();
                  WebComp_Comp_grouptype.Name = "Wallet.registered.LegacyMultiSignatureNotOwner";
                  WebComp_Comp_grouptype_Component = "Wallet.registered.LegacyMultiSignatureNotOwner";
               }
               if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
               {
                  WebComp_Comp_grouptype.setjustcreated();
                  WebComp_Comp_grouptype.componentprepare(new Object[] {(string)"W0032",(string)""});
                  WebComp_Comp_grouptype.componentbind(new Object[] {});
               }
               if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_grouptype )
               {
                  context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                  WebComp_Comp_grouptype.componentdraw();
                  context.httpAjaxContext.ajax_rspEndCmp();
               }
               if ( ! AV10groupView.gxTpr_Isactive )
               {
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
               }
               else
               {
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_walletbalance = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_walletbalance_Component), StringUtil.Lower( "Wallet.registered.GroupWallet")) != 0 )
                  {
                     WebComp_Comp_walletbalance = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.groupwallet", new Object[] {context} );
                     WebComp_Comp_walletbalance.ComponentInit();
                     WebComp_Comp_walletbalance.Name = "Wallet.registered.GroupWallet";
                     WebComp_Comp_walletbalance_Component = "Wallet.registered.GroupWallet";
                  }
                  if ( StringUtil.Len( WebComp_Comp_walletbalance_Component) != 0 )
                  {
                     WebComp_Comp_walletbalance.setjustcreated();
                     WebComp_Comp_walletbalance.componentprepare(new Object[] {(string)"W0040",(string)"",AV10groupView.gxTpr_Groupid});
                     WebComp_Comp_walletbalance.componentbind(new Object[] {(string)""});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_walletbalance )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0040"+"");
                     WebComp_Comp_walletbalance.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
                  if ( ( AV10groupView.gxTpr_Grouptype == 80 ) || ( AV10groupView.gxTpr_Grouptype == 90 ) )
                  {
                     /* Object Property */
                     if ( true )
                     {
                        bDynCreated_Comp_signatures = true;
                     }
                     if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_signatures_Component), StringUtil.Lower( "Wallet.registered.MuSig2RoomsWC")) != 0 )
                     {
                        WebComp_Comp_signatures = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.musig2roomswc", new Object[] {context} );
                        WebComp_Comp_signatures.ComponentInit();
                        WebComp_Comp_signatures.Name = "Wallet.registered.MuSig2RoomsWC";
                        WebComp_Comp_signatures_Component = "Wallet.registered.MuSig2RoomsWC";
                     }
                     if ( StringUtil.Len( WebComp_Comp_signatures_Component) != 0 )
                     {
                        WebComp_Comp_signatures.setjustcreated();
                        WebComp_Comp_signatures.componentprepare(new Object[] {(string)"W0048",(string)"",AV10groupView.gxTpr_Groupid});
                        WebComp_Comp_signatures.componentbind(new Object[] {(string)""});
                     }
                     if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_signatures )
                     {
                        context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0048"+"");
                        WebComp_Comp_signatures.componentdraw();
                        context.httpAjaxContext.ajax_rspEndCmp();
                     }
                  }
                  else
                  {
                     /* Object Property */
                     if ( true )
                     {
                        bDynCreated_Comp_signatures = true;
                     }
                     if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_signatures_Component), StringUtil.Lower( "Wallet.registered.LegacyAllSignatures")) != 0 )
                     {
                        WebComp_Comp_signatures = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.legacyallsignatures", new Object[] {context} );
                        WebComp_Comp_signatures.ComponentInit();
                        WebComp_Comp_signatures.Name = "Wallet.registered.LegacyAllSignatures";
                        WebComp_Comp_signatures_Component = "Wallet.registered.LegacyAllSignatures";
                     }
                     if ( StringUtil.Len( WebComp_Comp_signatures_Component) != 0 )
                     {
                        WebComp_Comp_signatures.setjustcreated();
                        WebComp_Comp_signatures.componentprepare(new Object[] {(string)"W0048",(string)"",AV10groupView.gxTpr_Groupid});
                        WebComp_Comp_signatures.componentbind(new Object[] {(string)""});
                     }
                     if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_signatures )
                     {
                        context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0048"+"");
                        WebComp_Comp_signatures.componentdraw();
                        context.httpAjaxContext.ajax_rspEndCmp();
                     }
                  }
               }
            }
            else if ( ( ( AV10groupView.gxTpr_Grouptype == 20 ) || ( AV10groupView.gxTpr_Grouptype == 25 ) ) && AV10groupView.gxTpr_Amigroupowner )
            {
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)5});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)6});
               /* Object Property */
               if ( true )
               {
                  bDynCreated_Comp_grouptype = true;
               }
               if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_grouptype_Component), StringUtil.Lower( "Wallet.registered.TimeWalletConfig")) != 0 )
               {
                  WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.timewalletconfig", new Object[] {context} );
                  WebComp_Comp_grouptype.ComponentInit();
                  WebComp_Comp_grouptype.Name = "Wallet.registered.TimeWalletConfig";
                  WebComp_Comp_grouptype_Component = "Wallet.registered.TimeWalletConfig";
               }
               if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
               {
                  WebComp_Comp_grouptype.setjustcreated();
                  WebComp_Comp_grouptype.componentprepare(new Object[] {(string)"W0032",(string)""});
                  WebComp_Comp_grouptype.componentbind(new Object[] {});
               }
               if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_grouptype )
               {
                  context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                  WebComp_Comp_grouptype.componentdraw();
                  context.httpAjaxContext.ajax_rspEndCmp();
               }
               if ( ! AV10groupView.gxTpr_Isactive )
               {
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
               }
               else
               {
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_bountywallet = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_bountywallet_Component), StringUtil.Lower( "Wallet.registered.BountyWallet")) != 0 )
                  {
                     WebComp_Comp_bountywallet = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.bountywallet", new Object[] {context} );
                     WebComp_Comp_bountywallet.ComponentInit();
                     WebComp_Comp_bountywallet.Name = "Wallet.registered.BountyWallet";
                     WebComp_Comp_bountywallet_Component = "Wallet.registered.BountyWallet";
                  }
                  if ( StringUtil.Len( WebComp_Comp_bountywallet_Component) != 0 )
                  {
                     WebComp_Comp_bountywallet.setjustcreated();
                     WebComp_Comp_bountywallet.componentprepare(new Object[] {(string)"W0056",(string)"",AV10groupView.gxTpr_Bountygroupid});
                     WebComp_Comp_bountywallet.componentbind(new Object[] {(string)""});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_bountywallet )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0056"+"");
                     WebComp_Comp_bountywallet.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
            }
            else if ( ( ( AV10groupView.gxTpr_Grouptype == 20 ) || ( AV10groupView.gxTpr_Grouptype == 25 ) ) && ! AV10groupView.gxTpr_Amigroupowner && ( AV10groupView.gxTpr_Subgrouptype == 30 ) )
            {
               /* Object Property */
               if ( true )
               {
                  bDynCreated_Comp_grouptype = true;
               }
               if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_grouptype_Component), StringUtil.Lower( "Wallet.registered.TimedWalletBackupNotOwner")) != 0 )
               {
                  WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.timedwalletbackupnotowner", new Object[] {context} );
                  WebComp_Comp_grouptype.ComponentInit();
                  WebComp_Comp_grouptype.Name = "Wallet.registered.TimedWalletBackupNotOwner";
                  WebComp_Comp_grouptype_Component = "Wallet.registered.TimedWalletBackupNotOwner";
               }
               if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
               {
                  WebComp_Comp_grouptype.setjustcreated();
                  WebComp_Comp_grouptype.componentprepare(new Object[] {(string)"W0032",(string)""});
                  WebComp_Comp_grouptype.componentbind(new Object[] {});
               }
               if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_grouptype )
               {
                  context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                  WebComp_Comp_grouptype.componentdraw();
                  context.httpAjaxContext.ajax_rspEndCmp();
               }
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)5});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)6});
            }
            else if ( ( ( AV10groupView.gxTpr_Grouptype == 20 ) || ( AV10groupView.gxTpr_Grouptype == 25 ) ) && ! AV10groupView.gxTpr_Amigroupowner && ( AV10groupView.gxTpr_Subgrouptype == 20 ) )
            {
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)5});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)6});
               if ( ! AV10groupView.gxTpr_Isactive )
               {
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_grouptype = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_grouptype_Component), StringUtil.Lower( "Wallet.registered.TimedWalletBountyNotOwner")) != 0 )
                  {
                     WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.timedwalletbountynotowner", new Object[] {context} );
                     WebComp_Comp_grouptype.ComponentInit();
                     WebComp_Comp_grouptype.Name = "Wallet.registered.TimedWalletBountyNotOwner";
                     WebComp_Comp_grouptype_Component = "Wallet.registered.TimedWalletBountyNotOwner";
                  }
                  if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
                  {
                     WebComp_Comp_grouptype.setjustcreated();
                     WebComp_Comp_grouptype.componentprepare(new Object[] {(string)"W0032",(string)""});
                     WebComp_Comp_grouptype.componentbind(new Object[] {});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_grouptype )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                     WebComp_Comp_grouptype.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
               }
               else
               {
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)1});
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_bountywallet = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_bountywallet_Component), StringUtil.Lower( "Wallet.registered.BountyWallet")) != 0 )
                  {
                     WebComp_Comp_bountywallet = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.bountywallet", new Object[] {context} );
                     WebComp_Comp_bountywallet.ComponentInit();
                     WebComp_Comp_bountywallet.Name = "Wallet.registered.BountyWallet";
                     WebComp_Comp_bountywallet_Component = "Wallet.registered.BountyWallet";
                  }
                  if ( StringUtil.Len( WebComp_Comp_bountywallet_Component) != 0 )
                  {
                     WebComp_Comp_bountywallet.setjustcreated();
                     WebComp_Comp_bountywallet.componentprepare(new Object[] {(string)"W0056",(string)"",AV10groupView.gxTpr_Groupid});
                     WebComp_Comp_bountywallet.componentbind(new Object[] {(string)""});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_bountywallet )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0056"+"");
                     WebComp_Comp_bountywallet.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
            }
            else if ( ( AV10groupView.gxTpr_Grouptype == 40 ) && AV10groupView.gxTpr_Amigroupowner )
            {
               /* Object Property */
               if ( true )
               {
                  bDynCreated_Comp_grouptype = true;
               }
               if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_grouptype_Component), StringUtil.Lower( "Wallet.registered.SmartGroupEncryptedPasswords")) != 0 )
               {
                  WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.smartgroupencryptedpasswords", new Object[] {context} );
                  WebComp_Comp_grouptype.ComponentInit();
                  WebComp_Comp_grouptype.Name = "Wallet.registered.SmartGroupEncryptedPasswords";
                  WebComp_Comp_grouptype_Component = "Wallet.registered.SmartGroupEncryptedPasswords";
               }
               if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
               {
                  WebComp_Comp_grouptype.setjustcreated();
                  WebComp_Comp_grouptype.componentprepare(new Object[] {(string)"W0032",(string)""});
                  WebComp_Comp_grouptype.componentbind(new Object[] {});
               }
               if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_grouptype )
               {
                  context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                  WebComp_Comp_grouptype.componentdraw();
                  context.httpAjaxContext.ajax_rspEndCmp();
               }
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
               /* Object Property */
               if ( true )
               {
                  bDynCreated_Comp_passwords = true;
               }
               if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_passwords_Component), StringUtil.Lower( "Wallet.PasswordsWC")) != 0 )
               {
                  WebComp_Comp_passwords = getWebComponent(GetType(), "GeneXus.Programs", "wallet.passwordswc", new Object[] {context} );
                  WebComp_Comp_passwords.ComponentInit();
                  WebComp_Comp_passwords.Name = "Wallet.PasswordsWC";
                  WebComp_Comp_passwords_Component = "Wallet.PasswordsWC";
               }
               if ( StringUtil.Len( WebComp_Comp_passwords_Component) != 0 )
               {
                  WebComp_Comp_passwords.setjustcreated();
                  WebComp_Comp_passwords.componentprepare(new Object[] {(string)"W0064",(string)"",AV10groupView.gxTpr_Groupid});
                  WebComp_Comp_passwords.componentbind(new Object[] {(string)""});
               }
               if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_passwords )
               {
                  context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0064"+"");
                  WebComp_Comp_passwords.componentdraw();
                  context.httpAjaxContext.ajax_rspEndCmp();
               }
               /* Object Property */
               if ( true )
               {
                  bDynCreated_Comp_tags = true;
               }
               if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_tags_Component), StringUtil.Lower( "Wallet.TagsWC")) != 0 )
               {
                  WebComp_Comp_tags = getWebComponent(GetType(), "GeneXus.Programs", "wallet.tagswc", new Object[] {context} );
                  WebComp_Comp_tags.ComponentInit();
                  WebComp_Comp_tags.Name = "Wallet.TagsWC";
                  WebComp_Comp_tags_Component = "Wallet.TagsWC";
               }
               if ( StringUtil.Len( WebComp_Comp_tags_Component) != 0 )
               {
                  WebComp_Comp_tags.setjustcreated();
                  WebComp_Comp_tags.componentprepare(new Object[] {(string)"W0072",(string)"",AV10groupView.gxTpr_Groupid});
                  WebComp_Comp_tags.componentbind(new Object[] {(string)""});
               }
               if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_tags )
               {
                  context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0072"+"");
                  WebComp_Comp_tags.componentdraw();
                  context.httpAjaxContext.ajax_rspEndCmp();
               }
            }
            else if ( ( AV10groupView.gxTpr_Grouptype == 40 ) && ! AV10groupView.gxTpr_Amigroupowner )
            {
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)1});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
               /* Object Property */
               if ( true )
               {
                  bDynCreated_Comp_passwords = true;
               }
               if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_passwords_Component), StringUtil.Lower( "Wallet.PasswordsWC")) != 0 )
               {
                  WebComp_Comp_passwords = getWebComponent(GetType(), "GeneXus.Programs", "wallet.passwordswc", new Object[] {context} );
                  WebComp_Comp_passwords.ComponentInit();
                  WebComp_Comp_passwords.Name = "Wallet.PasswordsWC";
                  WebComp_Comp_passwords_Component = "Wallet.PasswordsWC";
               }
               if ( StringUtil.Len( WebComp_Comp_passwords_Component) != 0 )
               {
                  WebComp_Comp_passwords.setjustcreated();
                  WebComp_Comp_passwords.componentprepare(new Object[] {(string)"W0064",(string)"",AV10groupView.gxTpr_Groupid});
                  WebComp_Comp_passwords.componentbind(new Object[] {(string)""});
               }
               if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_passwords )
               {
                  context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0064"+"");
                  WebComp_Comp_passwords.componentdraw();
                  context.httpAjaxContext.ajax_rspEndCmp();
               }
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)6});
            }
            else if ( ( AV10groupView.gxTpr_Grouptype == 50 ) && AV10groupView.gxTpr_Amigroupowner )
            {
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)5});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)6});
               /* Object Property */
               if ( true )
               {
                  bDynCreated_Comp_grouptype = true;
               }
               if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_grouptype_Component), StringUtil.Lower( "Wallet.registered.LegacyMultiSignature")) != 0 )
               {
                  WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.legacymultisignature", new Object[] {context} );
                  WebComp_Comp_grouptype.ComponentInit();
                  WebComp_Comp_grouptype.Name = "Wallet.registered.LegacyMultiSignature";
                  WebComp_Comp_grouptype_Component = "Wallet.registered.LegacyMultiSignature";
               }
               if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
               {
                  WebComp_Comp_grouptype.setjustcreated();
                  WebComp_Comp_grouptype.componentprepare(new Object[] {(string)"W0032",(string)""});
                  WebComp_Comp_grouptype.componentbind(new Object[] {});
               }
               if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_grouptype )
               {
                  context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                  WebComp_Comp_grouptype.componentdraw();
                  context.httpAjaxContext.ajax_rspEndCmp();
               }
               if ( ! AV10groupView.gxTpr_Isactive )
               {
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
               }
               else
               {
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_walletbalance = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_walletbalance_Component), StringUtil.Lower( "Wallet.registered.GroupWallet")) != 0 )
                  {
                     WebComp_Comp_walletbalance = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.groupwallet", new Object[] {context} );
                     WebComp_Comp_walletbalance.ComponentInit();
                     WebComp_Comp_walletbalance.Name = "Wallet.registered.GroupWallet";
                     WebComp_Comp_walletbalance_Component = "Wallet.registered.GroupWallet";
                  }
                  if ( StringUtil.Len( WebComp_Comp_walletbalance_Component) != 0 )
                  {
                     WebComp_Comp_walletbalance.setjustcreated();
                     WebComp_Comp_walletbalance.componentprepare(new Object[] {(string)"W0040",(string)"",AV10groupView.gxTpr_Groupid});
                     WebComp_Comp_walletbalance.componentbind(new Object[] {(string)""});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_walletbalance )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0040"+"");
                     WebComp_Comp_walletbalance.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_signatures = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_signatures_Component), StringUtil.Lower( "Wallet.registered.LegacyAllSignatures")) != 0 )
                  {
                     WebComp_Comp_signatures = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.legacyallsignatures", new Object[] {context} );
                     WebComp_Comp_signatures.ComponentInit();
                     WebComp_Comp_signatures.Name = "Wallet.registered.LegacyAllSignatures";
                     WebComp_Comp_signatures_Component = "Wallet.registered.LegacyAllSignatures";
                  }
                  if ( StringUtil.Len( WebComp_Comp_signatures_Component) != 0 )
                  {
                     WebComp_Comp_signatures.setjustcreated();
                     WebComp_Comp_signatures.componentprepare(new Object[] {(string)"W0048",(string)"",AV10groupView.gxTpr_Groupid});
                     WebComp_Comp_signatures.componentbind(new Object[] {(string)""});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_signatures )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0048"+"");
                     WebComp_Comp_signatures.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
            }
            else if ( ( AV10groupView.gxTpr_Grouptype == 50 ) && ! AV10groupView.gxTpr_Amigroupowner )
            {
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)5});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)6});
               /* Object Property */
               if ( true )
               {
                  bDynCreated_Comp_grouptype = true;
               }
               if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_grouptype_Component), StringUtil.Lower( "Wallet.registered.LegacyMultiSignatureNotOwner")) != 0 )
               {
                  WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.legacymultisignaturenotowner", new Object[] {context} );
                  WebComp_Comp_grouptype.ComponentInit();
                  WebComp_Comp_grouptype.Name = "Wallet.registered.LegacyMultiSignatureNotOwner";
                  WebComp_Comp_grouptype_Component = "Wallet.registered.LegacyMultiSignatureNotOwner";
               }
               if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
               {
                  WebComp_Comp_grouptype.setjustcreated();
                  WebComp_Comp_grouptype.componentprepare(new Object[] {(string)"W0032",(string)""});
                  WebComp_Comp_grouptype.componentbind(new Object[] {});
               }
               if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_grouptype )
               {
                  context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                  WebComp_Comp_grouptype.componentdraw();
                  context.httpAjaxContext.ajax_rspEndCmp();
               }
               if ( ! AV10groupView.gxTpr_Isactive )
               {
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
                  this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
               }
               else
               {
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_walletbalance = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_walletbalance_Component), StringUtil.Lower( "Wallet.registered.GroupWallet")) != 0 )
                  {
                     WebComp_Comp_walletbalance = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.groupwallet", new Object[] {context} );
                     WebComp_Comp_walletbalance.ComponentInit();
                     WebComp_Comp_walletbalance.Name = "Wallet.registered.GroupWallet";
                     WebComp_Comp_walletbalance_Component = "Wallet.registered.GroupWallet";
                  }
                  if ( StringUtil.Len( WebComp_Comp_walletbalance_Component) != 0 )
                  {
                     WebComp_Comp_walletbalance.setjustcreated();
                     WebComp_Comp_walletbalance.componentprepare(new Object[] {(string)"W0040",(string)"",AV10groupView.gxTpr_Groupid});
                     WebComp_Comp_walletbalance.componentbind(new Object[] {(string)""});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_walletbalance )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0040"+"");
                     WebComp_Comp_walletbalance.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_signatures = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_signatures_Component), StringUtil.Lower( "Wallet.registered.LegacyAllSignatures")) != 0 )
                  {
                     WebComp_Comp_signatures = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.legacyallsignatures", new Object[] {context} );
                     WebComp_Comp_signatures.ComponentInit();
                     WebComp_Comp_signatures.Name = "Wallet.registered.LegacyAllSignatures";
                     WebComp_Comp_signatures_Component = "Wallet.registered.LegacyAllSignatures";
                  }
                  if ( StringUtil.Len( WebComp_Comp_signatures_Component) != 0 )
                  {
                     WebComp_Comp_signatures.setjustcreated();
                     WebComp_Comp_signatures.componentprepare(new Object[] {(string)"W0048",(string)"",AV10groupView.gxTpr_Groupid});
                     WebComp_Comp_signatures.componentbind(new Object[] {(string)""});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_signatures )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0048"+"");
                     WebComp_Comp_signatures.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
            }
            else if ( AV10groupView.gxTpr_Grouptype == 70 )
            {
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)2});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)3});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)4});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)5});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)6});
               if ( AV10groupView.gxTpr_Amigroupowner )
               {
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_grouptype = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_grouptype_Component), StringUtil.Lower( "Wallet.registered.LegacyMultiSignature")) != 0 )
                  {
                     WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.legacymultisignature", new Object[] {context} );
                     WebComp_Comp_grouptype.ComponentInit();
                     WebComp_Comp_grouptype.Name = "Wallet.registered.LegacyMultiSignature";
                     WebComp_Comp_grouptype_Component = "Wallet.registered.LegacyMultiSignature";
                  }
                  if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
                  {
                     WebComp_Comp_grouptype.setjustcreated();
                     WebComp_Comp_grouptype.componentprepare(new Object[] {(string)"W0032",(string)""});
                     WebComp_Comp_grouptype.componentbind(new Object[] {});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_grouptype )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                     WebComp_Comp_grouptype.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               else
               {
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_grouptype = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_grouptype_Component), StringUtil.Lower( "Wallet.registered.LegacyMultiSignatureNotOwner")) != 0 )
                  {
                     WebComp_Comp_grouptype = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.legacymultisignaturenotowner", new Object[] {context} );
                     WebComp_Comp_grouptype.ComponentInit();
                     WebComp_Comp_grouptype.Name = "Wallet.registered.LegacyMultiSignatureNotOwner";
                     WebComp_Comp_grouptype_Component = "Wallet.registered.LegacyMultiSignatureNotOwner";
                  }
                  if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
                  {
                     WebComp_Comp_grouptype.setjustcreated();
                     WebComp_Comp_grouptype.componentprepare(new Object[] {(string)"W0032",(string)""});
                     WebComp_Comp_grouptype.componentbind(new Object[] {});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_grouptype )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0032"+"");
                     WebComp_Comp_grouptype.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
               }
               if ( AV10groupView.gxTpr_Isactive )
               {
                  /* Object Property */
                  if ( true )
                  {
                     bDynCreated_Comp_groupchat = true;
                  }
                  if ( StringUtil.StrCmp(StringUtil.Lower( WebComp_Comp_groupchat_Component), StringUtil.Lower( "Wallet.registered.GroupChatWC")) != 0 )
                  {
                     WebComp_Comp_groupchat = getWebComponent(GetType(), "GeneXus.Programs", "wallet.registered.groupchatwc", new Object[] {context} );
                     WebComp_Comp_groupchat.ComponentInit();
                     WebComp_Comp_groupchat.Name = "Wallet.registered.GroupChatWC";
                     WebComp_Comp_groupchat_Component = "Wallet.registered.GroupChatWC";
                  }
                  if ( StringUtil.Len( WebComp_Comp_groupchat_Component) != 0 )
                  {
                     WebComp_Comp_groupchat.setjustcreated();
                     WebComp_Comp_groupchat.componentprepare(new Object[] {(string)"W0104",(string)"",AV10groupView.gxTpr_Groupid});
                     WebComp_Comp_groupchat.componentbind(new Object[] {(string)""});
                  }
                  if ( isFullAjaxMode( ) || isAjaxCallMode( ) && bDynCreated_Comp_groupchat )
                  {
                     context.httpAjaxContext.ajax_rspStartCmp("gxHTMLWrpW0104"+"");
                     WebComp_Comp_groupchat.componentdraw();
                     context.httpAjaxContext.ajax_rspEndCmp();
                  }
                  Tabs_Activepagecontrolname = "GroupChatTab";
                  ucTabs.SendProperty(context, "", false, Tabs_Internalname, "ActivePageControlName", Tabs_Activepagecontrolname);
               }
            }
            else
            {
               GX_msglist.addItem("This type of group is not implemented yet");
            }
            if ( ! ( ( ( ( AV10groupView.gxTpr_Grouptype == 30 ) || ( AV10groupView.gxTpr_Grouptype == 35 ) ) || ( AV10groupView.gxTpr_Grouptype == 50 ) || ( AV10groupView.gxTpr_Grouptype == 60 ) || ( AV10groupView.gxTpr_Grouptype == 80 ) || ( AV10groupView.gxTpr_Grouptype == 90 ) ) && AV10groupView.gxTpr_Isactive ) )
            {
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)7});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)8});
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)9});
            }
            if ( ! ( ( AV10groupView.gxTpr_Grouptype == 70 ) && AV10groupView.gxTpr_Isactive ) )
            {
               this.executeUsercontrolMethod("", false, "TABSContainer", "HideTab", "", new Object[] {(short)10});
            }
         }
         /*  Sending Event outputs  */
         context.httpAjaxContext.ajax_rsp_assign_sdt_attri("", false, "AV10groupView", AV10groupView);
      }

      protected void E121G2( )
      {
         /* GlobalEvents_Refreshsmartgroup Routine */
         returnInSub = false;
         context.DoAjaxRefresh();
      }

      protected void nextLoad( )
      {
      }

      protected void E131G2( )
      {
         /* Load Routine */
         returnInSub = false;
      }

      public override void setparameters( Object[] obj )
      {
         createObjects();
         initialize();
         AV9groupId = (Guid)getParm(obj,0);
         AssignAttri("", false, "AV9groupId", AV9groupId.ToString());
      }

      public override string getresponse( string sGXDynURL )
      {
         initialize_properties( ) ;
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         sDynURL = sGXDynURL;
         nGotPars = (short)(1);
         nGXWrapped = (short)(1);
         context.SetWrapped(true);
         PA1G2( ) ;
         WS1G2( ) ;
         WE1G2( ) ;
         cleanup();
         context.SetWrapped(false);
         context.GX_msglist = BackMsgLst;
         return "";
      }

      public void responsestatic( string sGXDynURL )
      {
      }

      protected void define_styles( )
      {
         AddStyleSheetFile("Tab/BasicTab.css", "");
         AddThemeStyleSheetFile("", context.GetTheme( )+".css", "?"+GetCacheInvalidationToken( ));
         if ( ! ( WebComp_Comp_grouptype == null ) )
         {
            if ( StringUtil.Len( WebComp_Comp_grouptype_Component) != 0 )
            {
               WebComp_Comp_grouptype.componentthemes();
            }
         }
         if ( ! ( WebComp_Comp_walletbalance == null ) )
         {
            if ( StringUtil.Len( WebComp_Comp_walletbalance_Component) != 0 )
            {
               WebComp_Comp_walletbalance.componentthemes();
            }
         }
         if ( ! ( WebComp_Comp_signatures == null ) )
         {
            if ( StringUtil.Len( WebComp_Comp_signatures_Component) != 0 )
            {
               WebComp_Comp_signatures.componentthemes();
            }
         }
         if ( ! ( WebComp_Comp_bountywallet == null ) )
         {
            if ( StringUtil.Len( WebComp_Comp_bountywallet_Component) != 0 )
            {
               WebComp_Comp_bountywallet.componentthemes();
            }
         }
         if ( ! ( WebComp_Comp_passwords == null ) )
         {
            if ( StringUtil.Len( WebComp_Comp_passwords_Component) != 0 )
            {
               WebComp_Comp_passwords.componentthemes();
            }
         }
         if ( ! ( WebComp_Comp_tags == null ) )
         {
            if ( StringUtil.Len( WebComp_Comp_tags_Component) != 0 )
            {
               WebComp_Comp_tags.componentthemes();
            }
         }
         if ( ! ( WebComp_Comp_groupaddresses == null ) )
         {
            if ( StringUtil.Len( WebComp_Comp_groupaddresses_Component) != 0 )
            {
               WebComp_Comp_groupaddresses.componentthemes();
            }
         }
         if ( ! ( WebComp_Comp_grouppaymentrequests == null ) )
         {
            if ( StringUtil.Len( WebComp_Comp_grouppaymentrequests_Component) != 0 )
            {
               WebComp_Comp_grouppaymentrequests.componentthemes();
            }
         }
         if ( ! ( WebComp_Comp_grouptransactions == null ) )
         {
            if ( StringUtil.Len( WebComp_Comp_grouptransactions_Component) != 0 )
            {
               WebComp_Comp_grouptransactions.componentthemes();
            }
         }
         if ( ! ( WebComp_Comp_groupchat == null ) )
         {
            if ( StringUtil.Len( WebComp_Comp_groupchat_Component) != 0 )
            {
               WebComp_Comp_groupchat.componentthemes();
            }
         }
         bool outputEnabled = isOutputEnabled( );
         if ( context.isSpaRequest( ) )
         {
            enableOutput();
         }
         idxLst = 1;
         while ( idxLst <= Form.Jscriptsrc.Count )
         {
            context.AddJavascriptSource(StringUtil.RTrim( ((string)Form.Jscriptsrc.Item(idxLst))), "?2026121517243195", true, true, false);
            idxLst = (int)(idxLst+1);
         }
         if ( ! outputEnabled )
         {
            if ( context.isSpaRequest( ) )
            {
               disableOutput();
            }
         }
         /* End function define_styles */
      }

      protected void include_jscripts( )
      {
         context.AddJavascriptSource("messages.eng.js", "?"+GetCacheInvalidationToken( ), false, true, false);
         context.AddJavascriptSource("wallet/registered/smartgroup.js", "?2026121517243196", false, true, false);
         context.AddJavascriptSource("shared/HistoryManager/HistoryManager.js", "", false, true, false);
         context.AddJavascriptSource("shared/HistoryManager/rsh/json2005.js", "", false, true, false);
         context.AddJavascriptSource("shared/HistoryManager/rsh/rsh.js", "", false, true, false);
         context.AddJavascriptSource("shared/HistoryManager/HistoryManagerCreate.js", "", false, true, false);
         context.AddJavascriptSource("Tab/BasicTabRender.js", "", false, true, false);
         /* End function include_jscripts */
      }

      protected void init_web_controls( )
      {
         cmbavCtlgrouptype.Name = "CTLGROUPTYPE";
         cmbavCtlgrouptype.WebTags = "";
         cmbavCtlgrouptype.addItem("0", "Select Group Type", 0);
         cmbavCtlgrouptype.addItem("10", "Wallet Backup", 0);
         cmbavCtlgrouptype.addItem("30", "Delegated Multi Signature Wallet (Taproot, deprecated)", 0);
         cmbavCtlgrouptype.addItem("35", "Delegated Multi Signature Wallet", 0);
         cmbavCtlgrouptype.addItem("40", "Encrypted Passwords", 0);
         cmbavCtlgrouptype.addItem("20", "Time Encrypted Vault (Taproot, deprecated)", 0);
         cmbavCtlgrouptype.addItem("25", "Time Encrypted Vault", 0);
         cmbavCtlgrouptype.addItem("50", "Multi Signature Wallet", 0);
         cmbavCtlgrouptype.addItem("60", "Multi Signature Wallet (Taproot, deprecated)", 0);
         cmbavCtlgrouptype.addItem("70", "Group Chat", 0);
         cmbavCtlgrouptype.addItem("80", "Advanced Delegated Multi Signature Wallet (Taproot, deprecated)", 0);
         cmbavCtlgrouptype.addItem("90", "Advanced Multi Signature Wallet (Taproot, deprecated)", 0);
         if ( cmbavCtlgrouptype.ItemCount > 0 )
         {
            AV10groupView.gxTpr_Grouptype = (short)(Math.Round(NumberUtil.Val( cmbavCtlgrouptype.getValidValue(StringUtil.Trim( StringUtil.Str( (decimal)(AV10groupView.gxTpr_Grouptype), 4, 0))), "."), 18, MidpointRounding.ToEven));
         }
         chkavCtlamigroupowner.Name = "CTLAMIGROUPOWNER";
         chkavCtlamigroupowner.WebTags = "";
         chkavCtlamigroupowner.Caption = "I am group Owner";
         AssignProp("", false, chkavCtlamigroupowner_Internalname, "TitleCaption", chkavCtlamigroupowner.Caption, true);
         chkavCtlamigroupowner.CheckedValue = "false";
         chkavCtlisactive.Name = "CTLISACTIVE";
         chkavCtlisactive.WebTags = "";
         chkavCtlisactive.Caption = "is Active";
         AssignProp("", false, chkavCtlisactive_Internalname, "TitleCaption", chkavCtlisactive.Caption, true);
         chkavCtlisactive.CheckedValue = "false";
         /* End function init_web_controls */
      }

      protected void init_default_properties( )
      {
         cmbavCtlgrouptype_Internalname = "CTLGROUPTYPE";
         edtavCtlgroupname_Internalname = "CTLGROUPNAME";
         chkavCtlamigroupowner_Internalname = "CTLAMIGROUPOWNER";
         chkavCtlisactive_Internalname = "CTLISACTIVE";
         lblGropuinfo_title_Internalname = "GROPUINFO_TITLE";
         divTabpage1table_Internalname = "TABPAGE1TABLE";
         lblWalletbalance_title_Internalname = "WALLETBALANCE_TITLE";
         divTabpage2table_Internalname = "TABPAGE2TABLE";
         lblSignatures_title_Internalname = "SIGNATURES_TITLE";
         divTabpage1table1_Internalname = "TABPAGE1TABLE1";
         lblBountywallet_title_Internalname = "BOUNTYWALLET_TITLE";
         divTabpage1table2_Internalname = "TABPAGE1TABLE2";
         lblPasswords_title_Internalname = "PASSWORDS_TITLE";
         divTabpage1table3_Internalname = "TABPAGE1TABLE3";
         lblTags_title_Internalname = "TAGS_TITLE";
         divTabpage1table4_Internalname = "TABPAGE1TABLE4";
         lblGroupaddresses_title_Internalname = "GROUPADDRESSES_TITLE";
         divTabpage1table5_Internalname = "TABPAGE1TABLE5";
         lblGrouppaymentrequests_title_Internalname = "GROUPPAYMENTREQUESTS_TITLE";
         divTabpage1table6_Internalname = "TABPAGE1TABLE6";
         lblGrouptransactions_title_Internalname = "GROUPTRANSACTIONS_TITLE";
         divTabpage1table7_Internalname = "TABPAGE1TABLE7";
         lblGroupchattab_title_Internalname = "GROUPCHATTAB_TITLE";
         divTabpage1table8_Internalname = "TABPAGE1TABLE8";
         Tabs_Internalname = "TABS";
         divMaintable_Internalname = "MAINTABLE";
         Form.Internalname = "FORM";
      }

      public override void initialize_properties( )
      {
         context.SetDefaultTheme("Wallet.registered.ChatbotDesignSystem", true);
         if ( context.isSpaRequest( ) )
         {
            disableJsOutput();
         }
         init_default_properties( ) ;
         chkavCtlisactive.Caption = "is Active";
         chkavCtlamigroupowner.Caption = "I am group Owner";
         chkavCtlisactive.Enabled = -1;
         chkavCtlamigroupowner.Enabled = -1;
         edtavCtlgroupname_Enabled = -1;
         cmbavCtlgrouptype.Enabled = -1;
         chkavCtlisactive.Enabled = 0;
         chkavCtlamigroupowner.Enabled = 0;
         edtavCtlgroupname_Jsonclick = "";
         edtavCtlgroupname_Enabled = 0;
         cmbavCtlgrouptype_Jsonclick = "";
         cmbavCtlgrouptype.Enabled = 0;
         Tabs_Historymanagement = Convert.ToBoolean( 0);
         Tabs_Class = "Tab";
         Tabs_Pagecount = 10;
         Form.Headerrawhtml = "";
         Form.Background = "";
         Form.Textcolor = 0;
         Form.Backcolor = (int)(0xFFFFFF);
         Form.Caption = "Smart Group";
         if ( context.isSpaRequest( ) )
         {
            enableJsOutput();
         }
      }

      public override bool SupportAjaxEvent( )
      {
         return true ;
      }

      public override void InitializeDynEvents( )
      {
         setEventMetadata("REFRESH","""{"handler":"Refresh","iparms":[{"av":"cmbavCtlgrouptype"},{"av":"GXV1","fld":"CTLGROUPTYPE","pic":"ZZZ9","type":"int"},{"av":"GXV2","fld":"CTLGROUPNAME","type":"char"},{"av":"GXV3","fld":"CTLAMIGROUPOWNER","type":"boolean"},{"av":"GXV4","fld":"CTLISACTIVE","type":"boolean"}]""");
         setEventMetadata("REFRESH",""","oparms":[{"av":"AV10groupView","fld":"vGROUPVIEW","type":""},{"ctrl":"COMP_GROUPTYPE"},{"ctrl":"COMP_GROUPCHAT"},{"av":"Tabs_Activepagecontrolname","ctrl":"TABS","prop":"ActivePageControlName"},{"ctrl":"COMP_WALLETBALANCE"},{"ctrl":"COMP_SIGNATURES"},{"ctrl":"COMP_PASSWORDS"},{"ctrl":"COMP_TAGS"},{"ctrl":"COMP_BOUNTYWALLET"}]}""");
         setEventMetadata("GLOBALEVENTS.REFRESHSMARTGROUP","""{"handler":"E121G2","iparms":[]}""");
         setEventMetadata("VALIDV_GXV1","""{"handler":"Validv_Gxv1","iparms":[]}""");
         return  ;
      }

      public override void cleanup( )
      {
         CloseCursors();
         if ( IsMain )
         {
            context.CloseConnections();
         }
      }

      public override void initialize( )
      {
         wcpOAV9groupId = Guid.Empty;
         Tabs_Activepagecontrolname = "";
         gxfirstwebparm = "";
         gxfirstwebparm_bkp = "";
         sDynURL = "";
         FormProcess = "";
         bodyStyle = "";
         GXKey = "";
         forbiddenHiddens = new GXProperties();
         AV10groupView = new GeneXus.Programs.wallet.registered.SdtGroupListItem(context);
         AV11componentName = "";
         GX_FocusControl = "";
         Form = new GXWebForm();
         sPrefix = "";
         TempTags = "";
         ClassString = "";
         StyleString = "";
         ucTabs = new GXUserControl();
         lblGropuinfo_title_Jsonclick = "";
         WebComp_Comp_grouptype_Component = "";
         OldComp_grouptype = "";
         lblWalletbalance_title_Jsonclick = "";
         WebComp_Comp_walletbalance_Component = "";
         OldComp_walletbalance = "";
         lblSignatures_title_Jsonclick = "";
         WebComp_Comp_signatures_Component = "";
         OldComp_signatures = "";
         lblBountywallet_title_Jsonclick = "";
         WebComp_Comp_bountywallet_Component = "";
         OldComp_bountywallet = "";
         lblPasswords_title_Jsonclick = "";
         WebComp_Comp_passwords_Component = "";
         OldComp_passwords = "";
         lblTags_title_Jsonclick = "";
         WebComp_Comp_tags_Component = "";
         OldComp_tags = "";
         lblGroupaddresses_title_Jsonclick = "";
         WebComp_Comp_groupaddresses_Component = "";
         OldComp_groupaddresses = "";
         lblGrouppaymentrequests_title_Jsonclick = "";
         WebComp_Comp_grouppaymentrequests_Component = "";
         OldComp_grouppaymentrequests = "";
         lblGrouptransactions_title_Jsonclick = "";
         WebComp_Comp_grouptransactions_Component = "";
         OldComp_grouptransactions = "";
         lblGroupchattab_title_Jsonclick = "";
         WebComp_Comp_groupchat_Component = "";
         OldComp_groupchat = "";
         sEvt = "";
         EvtGridId = "";
         EvtRowId = "";
         sEvtType = "";
         hsh = "";
         GXt_SdtGroupListItem1 = new GeneXus.Programs.wallet.registered.SdtGroupListItem(context);
         BackMsgLst = new msglist();
         LclMsgLst = new msglist();
         WebComp_Comp_grouptype = new GeneXus.Http.GXNullWebComponent();
         WebComp_Comp_walletbalance = new GeneXus.Http.GXNullWebComponent();
         WebComp_Comp_signatures = new GeneXus.Http.GXNullWebComponent();
         WebComp_Comp_bountywallet = new GeneXus.Http.GXNullWebComponent();
         WebComp_Comp_passwords = new GeneXus.Http.GXNullWebComponent();
         WebComp_Comp_tags = new GeneXus.Http.GXNullWebComponent();
         WebComp_Comp_groupaddresses = new GeneXus.Http.GXNullWebComponent();
         WebComp_Comp_grouppaymentrequests = new GeneXus.Http.GXNullWebComponent();
         WebComp_Comp_grouptransactions = new GeneXus.Http.GXNullWebComponent();
         WebComp_Comp_groupchat = new GeneXus.Http.GXNullWebComponent();
         /* GeneXus formulas. */
         cmbavCtlgrouptype.Enabled = 0;
         edtavCtlgroupname_Enabled = 0;
         chkavCtlamigroupowner.Enabled = 0;
         chkavCtlisactive.Enabled = 0;
      }

      private short nGotPars ;
      private short GxWebError ;
      private short gxajaxcallmode ;
      private short wbEnd ;
      private short wbStart ;
      private short nCmpId ;
      private short nDonePA ;
      private short gxcookieaux ;
      private short nGXWrapped ;
      private int Tabs_Pagecount ;
      private int edtavCtlgroupname_Enabled ;
      private int idxLst ;
      private string Tabs_Activepagecontrolname ;
      private string gxfirstwebparm ;
      private string gxfirstwebparm_bkp ;
      private string sDynURL ;
      private string FormProcess ;
      private string bodyStyle ;
      private string GXKey ;
      private string AV11componentName ;
      private string Tabs_Class ;
      private string GX_FocusControl ;
      private string sPrefix ;
      private string divMaintable_Internalname ;
      private string cmbavCtlgrouptype_Internalname ;
      private string TempTags ;
      private string cmbavCtlgrouptype_Jsonclick ;
      private string edtavCtlgroupname_Internalname ;
      private string edtavCtlgroupname_Jsonclick ;
      private string chkavCtlamigroupowner_Internalname ;
      private string ClassString ;
      private string StyleString ;
      private string chkavCtlisactive_Internalname ;
      private string Tabs_Internalname ;
      private string lblGropuinfo_title_Internalname ;
      private string lblGropuinfo_title_Jsonclick ;
      private string divTabpage1table_Internalname ;
      private string WebComp_Comp_grouptype_Component ;
      private string OldComp_grouptype ;
      private string lblWalletbalance_title_Internalname ;
      private string lblWalletbalance_title_Jsonclick ;
      private string divTabpage2table_Internalname ;
      private string WebComp_Comp_walletbalance_Component ;
      private string OldComp_walletbalance ;
      private string lblSignatures_title_Internalname ;
      private string lblSignatures_title_Jsonclick ;
      private string divTabpage1table1_Internalname ;
      private string WebComp_Comp_signatures_Component ;
      private string OldComp_signatures ;
      private string lblBountywallet_title_Internalname ;
      private string lblBountywallet_title_Jsonclick ;
      private string divTabpage1table2_Internalname ;
      private string WebComp_Comp_bountywallet_Component ;
      private string OldComp_bountywallet ;
      private string lblPasswords_title_Internalname ;
      private string lblPasswords_title_Jsonclick ;
      private string divTabpage1table3_Internalname ;
      private string WebComp_Comp_passwords_Component ;
      private string OldComp_passwords ;
      private string lblTags_title_Internalname ;
      private string lblTags_title_Jsonclick ;
      private string divTabpage1table4_Internalname ;
      private string WebComp_Comp_tags_Component ;
      private string OldComp_tags ;
      private string lblGroupaddresses_title_Internalname ;
      private string lblGroupaddresses_title_Jsonclick ;
      private string divTabpage1table5_Internalname ;
      private string WebComp_Comp_groupaddresses_Component ;
      private string OldComp_groupaddresses ;
      private string lblGrouppaymentrequests_title_Internalname ;
      private string lblGrouppaymentrequests_title_Jsonclick ;
      private string divTabpage1table6_Internalname ;
      private string WebComp_Comp_grouppaymentrequests_Component ;
      private string OldComp_grouppaymentrequests ;
      private string lblGrouptransactions_title_Internalname ;
      private string lblGrouptransactions_title_Jsonclick ;
      private string divTabpage1table7_Internalname ;
      private string WebComp_Comp_grouptransactions_Component ;
      private string OldComp_grouptransactions ;
      private string lblGroupchattab_title_Internalname ;
      private string lblGroupchattab_title_Jsonclick ;
      private string divTabpage1table8_Internalname ;
      private string WebComp_Comp_groupchat_Component ;
      private string OldComp_groupchat ;
      private string sEvt ;
      private string EvtGridId ;
      private string EvtRowId ;
      private string sEvtType ;
      private string hsh ;
      private bool entryPointCalled ;
      private bool toggleJsOutput ;
      private bool Tabs_Historymanagement ;
      private bool wbLoad ;
      private bool Rfr0gs ;
      private bool wbErr ;
      private bool gxdyncontrolsrefreshing ;
      private bool returnInSub ;
      private bool bDynCreated_Comp_grouptype ;
      private bool bDynCreated_Comp_signatures ;
      private bool bDynCreated_Comp_walletbalance ;
      private bool bDynCreated_Comp_bountywallet ;
      private bool bDynCreated_Comp_passwords ;
      private bool bDynCreated_Comp_tags ;
      private bool bDynCreated_Comp_groupchat ;
      private Guid AV9groupId ;
      private Guid wcpOAV9groupId ;
      private GXWebComponent WebComp_Comp_grouptype ;
      private GXWebComponent WebComp_Comp_walletbalance ;
      private GXWebComponent WebComp_Comp_signatures ;
      private GXWebComponent WebComp_Comp_bountywallet ;
      private GXWebComponent WebComp_Comp_passwords ;
      private GXWebComponent WebComp_Comp_tags ;
      private GXWebComponent WebComp_Comp_groupaddresses ;
      private GXWebComponent WebComp_Comp_grouppaymentrequests ;
      private GXWebComponent WebComp_Comp_grouptransactions ;
      private GXWebComponent WebComp_Comp_groupchat ;
      private GXProperties forbiddenHiddens ;
      private GXUserControl ucTabs ;
      private GXWebForm Form ;
      private IGxDataStore dsDefault ;
      private GXCombobox cmbavCtlgrouptype ;
      private GXCheckbox chkavCtlamigroupowner ;
      private GXCheckbox chkavCtlisactive ;
      private GeneXus.Programs.wallet.registered.SdtGroupListItem AV10groupView ;
      private GeneXus.Programs.wallet.registered.SdtGroupListItem GXt_SdtGroupListItem1 ;
      private msglist BackMsgLst ;
      private msglist LclMsgLst ;
   }

}
