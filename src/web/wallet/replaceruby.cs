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
namespace GeneXus.Programs.wallet {
   public class replaceruby : GXDataArea
   {
      public replaceruby( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public replaceruby( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( string aP0_walletName )
      {
         this.AV16walletName = aP0_walletName;
         ExecuteImpl();
      }

      protected override void ExecutePrivate( )
      {
         isStatic = false;
         webExecute();
      }

      protected override void createObjects( )
      {
         cmbavRubydevice = new GXCombobox();
      }

      protected void INITWEB( )
      {
         initialize_properties( ) ;
         if ( nGotPars == 0 )
         {
            entryPointCalled = false;
            gxfirstwebparm = GetFirstPar( "walletName");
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
               gxfirstwebparm = GetFirstPar( "walletName");
            }
            else if ( StringUtil.StrCmp(gxfirstwebparm, "gxfullajaxEvt") == 0 )
            {
               if ( ! IsValidAjaxCall( true) )
               {
                  GxWebError = 1;
                  return  ;
               }
               gxfirstwebparm = GetFirstPar( "walletName");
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
               AV16walletName = gxfirstwebparm;
               AssignAttri("", false, "AV16walletName", AV16walletName);
               GxWebStd.gx_hidden_field( context, "gxhash_vWALLETNAME", GetSecureSignedToken( "", StringUtil.RTrim( context.localUtil.Format( AV16walletName, "")), context));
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
         PA3W2( ) ;
         gxajaxcallmode = (short)((isAjaxCallMode( ) ? 1 : 0));
         if ( ( gxajaxcallmode == 0 ) && ( GxWebError == 0 ) )
         {
            START3W2( ) ;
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
         context.WriteHtmlTextNl( "<form id=\"MAINFORM\" autocomplete=\"off\" name=\"MAINFORM\" method=\"post\" tabindex=-1  class=\"form-horizontal Form\" data-gx-class=\"form-horizontal Form\" novalidate action=\""+formatLink("wallet.replaceruby", new object[] {UrlEncode(StringUtil.RTrim(AV16walletName))}, new string[] {"walletName"}) +"\">") ;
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
         if ( context.isAjaxRequest( ) )
         {
            context.httpAjaxContext.ajax_rsp_assign_sdt_attri("", false, "vWALLETINFO", AV15walletInfo);
         }
         else
         {
            context.httpAjaxContext.ajax_rsp_assign_hidden_sdt("vWALLETINFO", AV15walletInfo);
         }
         GxWebStd.gx_hidden_field( context, "gxhash_vWALLETINFO", GetSecureSignedToken( "", AV15walletInfo, context));
         GxWebStd.gx_hidden_field( context, "vWALLETNAME", StringUtil.RTrim( AV16walletName));
         GxWebStd.gx_hidden_field( context, "gxhash_vWALLETNAME", GetSecureSignedToken( "", StringUtil.RTrim( context.localUtil.Format( AV16walletName, "")), context));
         GXKey = Decrypt64( context.GetCookie( "GX_SESSION_ID"), Crypto.GetServerKey( ));
      }

      protected void SendCloseFormHiddens( )
      {
         /* Send hidden variables. */
         /* Send saved values. */
         send_integrity_footer_hashes( ) ;
         if ( context.isAjaxRequest( ) )
         {
            context.httpAjaxContext.ajax_rsp_assign_sdt_attri("", false, "vWALLETINFO", AV15walletInfo);
         }
         else
         {
            context.httpAjaxContext.ajax_rsp_assign_hidden_sdt("vWALLETINFO", AV15walletInfo);
         }
         GxWebStd.gx_hidden_field( context, "gxhash_vWALLETINFO", GetSecureSignedToken( "", AV15walletInfo, context));
         GxWebStd.gx_hidden_field( context, "vWALLETNAME", StringUtil.RTrim( AV16walletName));
         GxWebStd.gx_hidden_field( context, "gxhash_vWALLETNAME", GetSecureSignedToken( "", StringUtil.RTrim( context.localUtil.Format( AV16walletName, "")), context));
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
      }

      public override void RenderHtmlContent( )
      {
         gxajaxcallmode = (short)((isAjaxCallMode( ) ? 1 : 0));
         if ( ( gxajaxcallmode == 0 ) && ( GxWebError == 0 ) )
         {
            context.WriteHtmlText( "<div") ;
            GxWebStd.ClassAttribute( context, "gx-ct-body"+" "+(String.IsNullOrEmpty(StringUtil.RTrim( Form.Class)) ? "form-horizontal Form" : Form.Class)+"-fx");
            context.WriteHtmlText( ">") ;
            WE3W2( ) ;
            context.WriteHtmlText( "</div>") ;
         }
      }

      public override void DispatchEvents( )
      {
         EVT3W2( ) ;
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
         return formatLink("wallet.replaceruby", new object[] {UrlEncode(StringUtil.RTrim(AV16walletName))}, new string[] {"walletName"})  ;
      }

      public override string GetPgmname( )
      {
         return "Wallet.ReplaceRuby" ;
      }

      public override string GetPgmdesc( )
      {
         return "Replace Ruby" ;
      }

      protected void WB3W0( )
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
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbhelp_Internalname, lblTbhelp_Caption, "", "", lblTbhelp_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 1, "HLP_Wallet/ReplaceRuby.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Control Group */
            GxWebStd.gx_group_start( context, grpGroupreplace_Internalname, "Replace Ruby", grpGroupreplace_Visible, 0, "px", 0, "px", "Group", "", "HLP_Wallet/ReplaceRuby.htm");
            /* Div Control */
            GxWebStd.gx_div_start( context, divGroupreplacetable_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavPassword_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavPassword_Internalname, "Password of the wallet", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 15,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavPassword_Internalname, StringUtil.RTrim( AV10password), StringUtil.RTrim( context.localUtil.Format( AV10password, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,15);\""+" "+"data-gx-password-reveal"+" ", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavPassword_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtavPassword_Enabled, 0, "text", "", 80, "chr", 1, "row", 100, -1, 0, 0, 0, 0, -1, true, "", "start", true, "", "HLP_Wallet/ReplaceRuby.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", edtavCode_Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavCode_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavCode_Internalname, "Enter Authenticator 6 digits code", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 20,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavCode_Internalname, StringUtil.RTrim( AV6code), StringUtil.RTrim( context.localUtil.Format( AV6code, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,20);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavCode_Jsonclick, 0, "Attribute", "", "", "", "", edtavCode_Visible, edtavCode_Enabled, 0, "text", "", 8, "chr", 1, "row", 8, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Wallet/ReplaceRuby.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", edtavRubyemulator_Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavRubyemulator_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavRubyemulator_Internalname, "Ruby emulator (RegTest), host:port", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 25,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavRubyemulator_Internalname, AV12rubyEmulator, StringUtil.RTrim( context.localUtil.Format( AV12rubyEmulator, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,25);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavRubyemulator_Jsonclick, 0, "Attribute", "", "", "", "", edtavRubyemulator_Visible, edtavRubyemulator_Enabled, 0, "text", "", 80, "chr", 1, "row", 100, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Wallet/ReplaceRuby.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+cmbavRubydevice_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, cmbavRubydevice_Internalname, "Ruby device (blank)", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 30,'',false,'',0)\"";
            /* ComboBox */
            GxWebStd.gx_combobox_ctrl1( context, cmbavRubydevice, cmbavRubydevice_Internalname, StringUtil.RTrim( AV11rubyDevice), 1, cmbavRubydevice_Jsonclick, 0, "'"+""+"'"+",false,"+"'"+""+"'", "svchar", "", 1, cmbavRubydevice.Enabled, 0, 0, 0, "em", 0, "", "", "Attribute", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,30);\"", "", true, 0, "HLP_Wallet/ReplaceRuby.htm");
            cmbavRubydevice.CurrentValue = StringUtil.RTrim( AV11rubyDevice);
            AssignProp("", false, cmbavRubydevice_Internalname, "Values", (string)(cmbavRubydevice.ToJavascriptSource()), true);
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 33,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttFindruby_Internalname, "", "Find Ruby", bttFindruby_Jsonclick, 5, "Find Ruby", "", StyleString, ClassString, 1, 1, "standard", "'"+""+"'"+",false,"+"'"+"E\\'FIND RUBY\\'."+"'", TempTags, "", context.GetButtonType( ), "HLP_Wallet/ReplaceRuby.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 36,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttBtnreplace_Internalname, "", "Replace Ruby", bttBtnreplace_Jsonclick, 5, "Replace Ruby", "", StyleString, ClassString, 1, 1, "standard", "'"+""+"'"+",false,"+"'"+"E\\'REPLACE RUBY\\'."+"'", TempTags, "", context.GetButtonType( ), "HLP_Wallet/ReplaceRuby.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            context.WriteHtmlText( "</fieldset>") ;
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbresult_Internalname, lblTbresult_Caption, "", "", lblTbresult_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_Wallet/ReplaceRuby.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, divButtonstable_Internalname, 1, 0, "px", 0, "px", "Flex", "start", "top", " "+"data-gx-flex"+" ", "flex-wrap:wrap;align-items:center;", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 44,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttOpenwallet_Internalname, "", "Open wallet", bttOpenwallet_Jsonclick, 7, "Open wallet", "", StyleString, ClassString, bttOpenwallet_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"e113w1_client"+"'", TempTags, "", 2, "HLP_Wallet/ReplaceRuby.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 46,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttReturntowallets_Internalname, "", "Return to Wallets", bttReturntowallets_Jsonclick, 7, "Return to Wallets", "", StyleString, ClassString, 1, 1, "standard", "'"+""+"'"+",false,"+"'"+"e123w1_client"+"'", TempTags, "", 2, "HLP_Wallet/ReplaceRuby.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
         }
         wbLoad = true;
      }

      protected void START3W2( )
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
         Form.Meta.addItem("description", "Replace Ruby", 0) ;
         context.wjLoc = "";
         context.nUserReturn = 0;
         context.wbHandled = 0;
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
         }
         wbErr = false;
         STRUP3W0( ) ;
      }

      protected void WS3W2( )
      {
         START3W2( ) ;
         EVT3W2( ) ;
      }

      protected void EVT3W2( )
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
                           else if ( StringUtil.StrCmp(sEvt, "START") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: Start */
                              E133W2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "VRUBYEMULATOR.CONTROLVALUECHANGED") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              E143W2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "'FIND RUBY'") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: 'Find Ruby' */
                              E153W2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "'REPLACE RUBY'") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: 'Replace Ruby' */
                              E163W2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "LOAD") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: Load */
                              E173W2 ();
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
                     context.wbHandled = 1;
                  }
               }
            }
         }
      }

      protected void WE3W2( )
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

      protected void PA3W2( )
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
               GX_FocusControl = edtavPassword_Internalname;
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
         if ( cmbavRubydevice.ItemCount > 0 )
         {
            AV11rubyDevice = cmbavRubydevice.getValidValue(AV11rubyDevice);
            AssignAttri("", false, "AV11rubyDevice", AV11rubyDevice);
         }
         if ( context.isAjaxRequest( ) )
         {
            cmbavRubydevice.CurrentValue = StringUtil.RTrim( AV11rubyDevice);
            AssignProp("", false, cmbavRubydevice_Internalname, "Values", cmbavRubydevice.ToJavascriptSource(), true);
         }
      }

      public void Refresh( )
      {
         send_integrity_hashes( ) ;
         RF3W2( ) ;
         if ( isFullAjaxMode( ) )
         {
            send_integrity_footer_hashes( ) ;
         }
      }

      protected void initialize_formulas( )
      {
         /* GeneXus formulas. */
      }

      protected void RF3W2( )
      {
         initialize_formulas( ) ;
         clear_multi_value_controls( ) ;
         gxdyncontrolsrefreshing = true;
         fix_multi_value_controls( ) ;
         gxdyncontrolsrefreshing = false;
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            /* Execute user event: Load */
            E173W2 ();
            WB3W0( ) ;
         }
      }

      protected void send_integrity_lvl_hashes3W2( )
      {
         if ( context.isAjaxRequest( ) )
         {
            context.httpAjaxContext.ajax_rsp_assign_sdt_attri("", false, "vWALLETINFO", AV15walletInfo);
         }
         else
         {
            context.httpAjaxContext.ajax_rsp_assign_hidden_sdt("vWALLETINFO", AV15walletInfo);
         }
         GxWebStd.gx_hidden_field( context, "gxhash_vWALLETINFO", GetSecureSignedToken( "", AV15walletInfo, context));
      }

      protected void before_start_formulas( )
      {
         fix_multi_value_controls( ) ;
      }

      protected void STRUP3W0( )
      {
         /* Before Start, stand alone formulas. */
         before_start_formulas( ) ;
         /* Execute Start event if defined. */
         context.wbGlbDoneStart = 0;
         /* Execute user event: Start */
         E133W2 ();
         context.wbGlbDoneStart = 1;
         /* After Start, stand alone formulas. */
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
            /* Read saved SDTs. */
            /* Read saved values. */
            AV16walletName = cgiGet( "vWALLETNAME");
            /* Read variables values. */
            AV10password = cgiGet( edtavPassword_Internalname);
            AssignAttri("", false, "AV10password", AV10password);
            AV6code = cgiGet( edtavCode_Internalname);
            AssignAttri("", false, "AV6code", AV6code);
            AV12rubyEmulator = cgiGet( edtavRubyemulator_Internalname);
            AssignAttri("", false, "AV12rubyEmulator", AV12rubyEmulator);
            cmbavRubydevice.CurrentValue = cgiGet( cmbavRubydevice_Internalname);
            AV11rubyDevice = cgiGet( cmbavRubydevice_Internalname);
            AssignAttri("", false, "AV11rubyDevice", AV11rubyDevice);
            /* Read subfile selected row values. */
            /* Read hidden variables. */
            GXKey = Decrypt64( context.GetCookie( "GX_SESSION_ID"), Crypto.GetServerKey( ));
         }
         else
         {
            dynload_actions( ) ;
         }
      }

      protected void GXStart( )
      {
         /* Execute user event: Start */
         E133W2 ();
         if (returnInSub) return;
      }

      protected void E133W2( )
      {
         /* Start Routine */
         returnInSub = false;
         GXt_SdtWalletInfo1 = AV15walletInfo;
         new GeneXus.Programs.wallet.selectwalletbyname(context ).execute(  AV16walletName, out  GXt_SdtWalletInfo1) ;
         AV15walletInfo = GXt_SdtWalletInfo1;
         edtavCode_Visible = (AV15walletInfo.gxTpr_Useauthenticator ? 1 : 0);
         AssignProp("", false, edtavCode_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavCode_Visible), 5, 0), true);
         AV12rubyEmulator = "127.0.0.1:30121";
         AssignAttri("", false, "AV12rubyEmulator", AV12rubyEmulator);
         bttOpenwallet_Visible = 0;
         AssignProp("", false, bttOpenwallet_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttOpenwallet_Visible), 5, 0), true);
         lblTbresult_Caption = "";
         AssignProp("", false, lblTbresult_Internalname, "Caption", lblTbresult_Caption, true);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV15walletInfo.gxTpr_Walletname)) || ( StringUtil.StrCmp(AV15walletInfo.gxTpr_Keystorage, "Ruby") != 0 ) )
         {
            lblTbhelp_Caption = "This is not a Ruby wallet";
            AssignProp("", false, lblTbhelp_Internalname, "Caption", lblTbhelp_Caption, true);
            grpGroupreplace_Visible = 0;
            AssignProp("", false, grpGroupreplace_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(grpGroupreplace_Visible), 5, 0), true);
         }
         else if ( ! new GeneXus.Programs.wallet.islocalrequest(context).executeUdp( ) )
         {
            lblTbhelp_Caption = "Ruby can be replaced only on the computer where the application runs";
            AssignProp("", false, lblTbhelp_Internalname, "Caption", lblTbhelp_Caption, true);
            grpGroupreplace_Visible = 0;
            AssignProp("", false, grpGroupreplace_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(grpGroupreplace_Visible), 5, 0), true);
         }
         else
         {
            lblTbhelp_Caption = StringUtil.Format( "<b>Replace the Ruby of the wallet %1.</b> Use it when its Ruby is lost, broken or erased (three wrong PINs): the wallet keeps its contacts, groups, HSM, transactions and settings.<br>"+"You need the password of this wallet and its recovery words. Connect a <b>blank</b> Ruby (new, or after Options &gt; Device &gt; Factory Reset) and choose it below.<br>"+"After Replace Ruby: on Ruby choose <b>Restore Wallet</b>, type the words of this wallet and choose a new PIN. The old Ruby will no longer open this wallet.", StringUtil.Trim( AV16walletName), "", "", "", "", "", "", "", "");
            AssignProp("", false, lblTbhelp_Internalname, "Caption", lblTbhelp_Caption, true);
            edtavRubyemulator_Visible = ((StringUtil.StrCmp(AV15walletInfo.gxTpr_Networktype, "RegTest")==0) ? 1 : 0);
            AssignProp("", false, edtavRubyemulator_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavRubyemulator_Visible), 5, 0), true);
            /* Execute user subroutine: 'FIND RUBY' */
            S112 ();
            if (returnInSub) return;
         }
      }

      protected void E143W2( )
      {
         /* Rubyemulator_Controlvaluechanged Routine */
         returnInSub = false;
         /* Execute user subroutine: 'FIND RUBY' */
         S112 ();
         if (returnInSub) return;
         /*  Sending Event outputs  */
         cmbavRubydevice.CurrentValue = StringUtil.RTrim( AV11rubyDevice);
         AssignProp("", false, cmbavRubydevice_Internalname, "Values", cmbavRubydevice.ToJavascriptSource(), true);
      }

      protected void E153W2( )
      {
         /* 'Find Ruby' Routine */
         returnInSub = false;
         /* Execute user subroutine: 'FIND RUBY' */
         S112 ();
         if (returnInSub) return;
         /*  Sending Event outputs  */
         cmbavRubydevice.CurrentValue = StringUtil.RTrim( AV11rubyDevice);
         AssignProp("", false, cmbavRubydevice_Internalname, "Values", cmbavRubydevice.ToJavascriptSource(), true);
      }

      protected void E163W2( )
      {
         /* 'Replace Ruby' Routine */
         returnInSub = false;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV10password)) )
         {
            GX_msglist.addItem("The password is mandatory");
         }
         else if ( String.IsNullOrEmpty(StringUtil.RTrim( AV11rubyDevice)) )
         {
            GX_msglist.addItem("Choose the Ruby device");
         }
         else
         {
            AV8error = "";
            AV9message = "";
            new GeneXus.Programs.wallet.replacerubydevice(context ).execute(  AV16walletName,  AV10password,  AV6code,  AV11rubyDevice, out  AV8error, out  AV9message) ;
            AV10password = "";
            AssignAttri("", false, "AV10password", AV10password);
            AV6code = "";
            AssignAttri("", false, "AV6code", AV6code);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
            {
               lblTbresult_Caption = AV9message;
               AssignProp("", false, lblTbresult_Internalname, "Caption", lblTbresult_Caption, true);
               this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"success",(string)"Ruby replaced",(string)AV9message}, true);
               grpGroupreplace_Visible = 0;
               AssignProp("", false, grpGroupreplace_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(grpGroupreplace_Visible), 5, 0), true);
               bttOpenwallet_Visible = 1;
               AssignProp("", false, bttOpenwallet_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttOpenwallet_Visible), 5, 0), true);
            }
            else
            {
               lblTbresult_Caption = AV8error;
               AssignProp("", false, lblTbresult_Internalname, "Caption", lblTbresult_Caption, true);
               this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"error",(string)"Ruby was not replaced",(string)AV8error}, true);
            }
         }
         /*  Sending Event outputs  */
      }

      protected void S112( )
      {
         /* 'FIND RUBY' Routine */
         returnInSub = false;
         cmbavRubydevice.removeAllItems();
         AV14rubyResult.FromJSonString(AV13rubyProcessor.finddevices(), null);
         AV5i = 1;
         while ( AV5i <= AV14rubyResult.gxTpr_Devices.Count )
         {
            cmbavRubydevice.addItem(StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV14rubyResult.gxTpr_Devices.Item(AV5i)).gxTpr_Device), "Ruby on "+StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV14rubyResult.gxTpr_Devices.Item(AV5i)).gxTpr_Device)+" ("+StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV14rubyResult.gxTpr_Devices.Item(AV5i)).gxTpr_State)+")", 0);
            AV5i = (short)(AV5i+1);
         }
         AV7emulatorDevice = "";
         if ( ( StringUtil.StrCmp(AV15walletInfo.gxTpr_Networktype, "RegTest") == 0 ) && ! String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV12rubyEmulator))) )
         {
            AV7emulatorDevice = "tcp:" + StringUtil.Trim( AV12rubyEmulator);
            cmbavRubydevice.addItem(AV7emulatorDevice, "Ruby emulator ("+AV7emulatorDevice+")", 0);
         }
         if ( AV14rubyResult.gxTpr_Devices.Count == 0 )
         {
            AV11rubyDevice = AV7emulatorDevice;
            AssignAttri("", false, "AV11rubyDevice", AV11rubyDevice);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV7emulatorDevice)) )
            {
               this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"warning",(string)"No Ruby found on USB",(string)"Connect Ruby and press Find Ruby"}, true);
            }
         }
         else
         {
            AV11rubyDevice = StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV14rubyResult.gxTpr_Devices.Item(1)).gxTpr_Device);
            AssignAttri("", false, "AV11rubyDevice", AV11rubyDevice);
         }
      }

      protected void nextLoad( )
      {
      }

      protected void E173W2( )
      {
         /* Load Routine */
         returnInSub = false;
      }

      public override void setparameters( Object[] obj )
      {
         createObjects();
         initialize();
         AV16walletName = (string)getParm(obj,0);
         AssignAttri("", false, "AV16walletName", AV16walletName);
         GxWebStd.gx_hidden_field( context, "gxhash_vWALLETNAME", GetSecureSignedToken( "", StringUtil.RTrim( context.localUtil.Format( AV16walletName, "")), context));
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
         PA3W2( ) ;
         WS3W2( ) ;
         WE3W2( ) ;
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
         AddThemeStyleSheetFile("", context.GetTheme( )+".css", "?"+GetCacheInvalidationToken( ));
         bool outputEnabled = isOutputEnabled( );
         if ( context.isSpaRequest( ) )
         {
            enableOutput();
         }
         idxLst = 1;
         while ( idxLst <= Form.Jscriptsrc.Count )
         {
            context.AddJavascriptSource(StringUtil.RTrim( ((string)Form.Jscriptsrc.Item(idxLst))), "?2026121517244897", true, true, false);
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
         context.AddJavascriptSource("wallet/replaceruby.js", "?2026121517244897", false, true, false);
         /* End function include_jscripts */
      }

      protected void init_web_controls( )
      {
         cmbavRubydevice.Name = "vRUBYDEVICE";
         cmbavRubydevice.WebTags = "";
         if ( cmbavRubydevice.ItemCount > 0 )
         {
            AV11rubyDevice = cmbavRubydevice.getValidValue(AV11rubyDevice);
            AssignAttri("", false, "AV11rubyDevice", AV11rubyDevice);
         }
         /* End function init_web_controls */
      }

      protected void init_default_properties( )
      {
         lblTbhelp_Internalname = "TBHELP";
         edtavPassword_Internalname = "vPASSWORD";
         edtavCode_Internalname = "vCODE";
         edtavRubyemulator_Internalname = "vRUBYEMULATOR";
         cmbavRubydevice_Internalname = "vRUBYDEVICE";
         bttFindruby_Internalname = "FINDRUBY";
         bttBtnreplace_Internalname = "BTNREPLACE";
         divGroupreplacetable_Internalname = "GROUPREPLACETABLE";
         grpGroupreplace_Internalname = "GROUPREPLACE";
         lblTbresult_Internalname = "TBRESULT";
         bttOpenwallet_Internalname = "OPENWALLET";
         bttReturntowallets_Internalname = "RETURNTOWALLETS";
         divButtonstable_Internalname = "BUTTONSTABLE";
         divMaintable_Internalname = "MAINTABLE";
         Form.Internalname = "FORM";
      }

      public override void initialize_properties( )
      {
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
         if ( context.isSpaRequest( ) )
         {
            disableJsOutput();
         }
         init_default_properties( ) ;
         bttOpenwallet_Visible = 1;
         lblTbresult_Caption = "TbResult";
         cmbavRubydevice_Jsonclick = "";
         cmbavRubydevice.Enabled = 1;
         edtavRubyemulator_Jsonclick = "";
         edtavRubyemulator_Enabled = 1;
         edtavRubyemulator_Visible = 1;
         edtavCode_Jsonclick = "";
         edtavCode_Enabled = 1;
         edtavCode_Visible = 1;
         edtavPassword_Jsonclick = "";
         edtavPassword_Enabled = 1;
         grpGroupreplace_Visible = 1;
         lblTbhelp_Caption = "TbHelp";
         Form.Headerrawhtml = "";
         Form.Background = "";
         Form.Textcolor = 0;
         Form.Backcolor = (int)(0xFFFFFF);
         Form.Caption = "Replace Ruby";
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
         setEventMetadata("REFRESH","""{"handler":"Refresh","iparms":[{"av":"AV15walletInfo","fld":"vWALLETINFO","hsh":true,"type":""},{"av":"AV16walletName","fld":"vWALLETNAME","hsh":true,"type":"char"}]}""");
         setEventMetadata("VRUBYEMULATOR.CONTROLVALUECHANGED","""{"handler":"E143W2","iparms":[{"av":"AV15walletInfo","fld":"vWALLETINFO","hsh":true,"type":""},{"av":"AV12rubyEmulator","fld":"vRUBYEMULATOR","type":"svchar"}]""");
         setEventMetadata("VRUBYEMULATOR.CONTROLVALUECHANGED",""","oparms":[{"av":"cmbavRubydevice"},{"av":"AV11rubyDevice","fld":"vRUBYDEVICE","type":"svchar"}]}""");
         setEventMetadata("'FIND RUBY'","""{"handler":"E153W2","iparms":[{"av":"AV15walletInfo","fld":"vWALLETINFO","hsh":true,"type":""},{"av":"AV12rubyEmulator","fld":"vRUBYEMULATOR","type":"svchar"}]""");
         setEventMetadata("'FIND RUBY'",""","oparms":[{"av":"cmbavRubydevice"},{"av":"AV11rubyDevice","fld":"vRUBYDEVICE","type":"svchar"}]}""");
         setEventMetadata("'REPLACE RUBY'","""{"handler":"E163W2","iparms":[{"av":"AV10password","fld":"vPASSWORD","type":"char"},{"av":"cmbavRubydevice"},{"av":"AV11rubyDevice","fld":"vRUBYDEVICE","type":"svchar"},{"av":"AV16walletName","fld":"vWALLETNAME","hsh":true,"type":"char"},{"av":"AV6code","fld":"vCODE","type":"char"}]""");
         setEventMetadata("'REPLACE RUBY'",""","oparms":[{"av":"AV10password","fld":"vPASSWORD","type":"char"},{"av":"AV6code","fld":"vCODE","type":"char"},{"av":"grpGroupreplace_Visible","ctrl":"GROUPREPLACE","prop":"Visible"},{"ctrl":"OPENWALLET","prop":"Visible"},{"av":"lblTbresult_Caption","ctrl":"TBRESULT","prop":"Caption"}]}""");
         setEventMetadata("'OPEN WALLET'","""{"handler":"E113W1","iparms":[{"av":"AV16walletName","fld":"vWALLETNAME","hsh":true,"type":"char"}]}""");
         setEventMetadata("'RETURN TO WALLETS'","""{"handler":"E123W1","iparms":[]}""");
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
         wcpOAV16walletName = "";
         gxfirstwebparm = "";
         gxfirstwebparm_bkp = "";
         sDynURL = "";
         FormProcess = "";
         bodyStyle = "";
         AV15walletInfo = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         GXKey = "";
         GX_FocusControl = "";
         Form = new GXWebForm();
         sPrefix = "";
         lblTbhelp_Jsonclick = "";
         TempTags = "";
         AV10password = "";
         AV6code = "";
         AV12rubyEmulator = "";
         AV11rubyDevice = "";
         ClassString = "";
         StyleString = "";
         bttFindruby_Jsonclick = "";
         bttBtnreplace_Jsonclick = "";
         lblTbresult_Jsonclick = "";
         bttOpenwallet_Jsonclick = "";
         bttReturntowallets_Jsonclick = "";
         sEvt = "";
         EvtGridId = "";
         EvtRowId = "";
         sEvtType = "";
         GXt_SdtWalletInfo1 = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         AV8error = "";
         AV9message = "";
         AV14rubyResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV13rubyProcessor = new GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor(context);
         AV7emulatorDevice = "";
         BackMsgLst = new msglist();
         LclMsgLst = new msglist();
         /* GeneXus formulas. */
      }

      private short nGotPars ;
      private short GxWebError ;
      private short gxajaxcallmode ;
      private short wbEnd ;
      private short wbStart ;
      private short nDonePA ;
      private short gxcookieaux ;
      private short AV5i ;
      private short nGXWrapped ;
      private int grpGroupreplace_Visible ;
      private int edtavPassword_Enabled ;
      private int edtavCode_Visible ;
      private int edtavCode_Enabled ;
      private int edtavRubyemulator_Visible ;
      private int edtavRubyemulator_Enabled ;
      private int bttOpenwallet_Visible ;
      private int idxLst ;
      private string AV16walletName ;
      private string wcpOAV16walletName ;
      private string gxfirstwebparm ;
      private string gxfirstwebparm_bkp ;
      private string sDynURL ;
      private string FormProcess ;
      private string bodyStyle ;
      private string GXKey ;
      private string GX_FocusControl ;
      private string sPrefix ;
      private string divMaintable_Internalname ;
      private string lblTbhelp_Internalname ;
      private string lblTbhelp_Caption ;
      private string lblTbhelp_Jsonclick ;
      private string grpGroupreplace_Internalname ;
      private string divGroupreplacetable_Internalname ;
      private string edtavPassword_Internalname ;
      private string TempTags ;
      private string AV10password ;
      private string edtavPassword_Jsonclick ;
      private string edtavCode_Internalname ;
      private string AV6code ;
      private string edtavCode_Jsonclick ;
      private string edtavRubyemulator_Internalname ;
      private string edtavRubyemulator_Jsonclick ;
      private string cmbavRubydevice_Internalname ;
      private string cmbavRubydevice_Jsonclick ;
      private string ClassString ;
      private string StyleString ;
      private string bttFindruby_Internalname ;
      private string bttFindruby_Jsonclick ;
      private string bttBtnreplace_Internalname ;
      private string bttBtnreplace_Jsonclick ;
      private string lblTbresult_Internalname ;
      private string lblTbresult_Caption ;
      private string lblTbresult_Jsonclick ;
      private string divButtonstable_Internalname ;
      private string bttOpenwallet_Internalname ;
      private string bttOpenwallet_Jsonclick ;
      private string bttReturntowallets_Internalname ;
      private string bttReturntowallets_Jsonclick ;
      private string sEvt ;
      private string EvtGridId ;
      private string EvtRowId ;
      private string sEvtType ;
      private bool entryPointCalled ;
      private bool toggleJsOutput ;
      private bool wbLoad ;
      private bool Rfr0gs ;
      private bool wbErr ;
      private bool gxdyncontrolsrefreshing ;
      private bool returnInSub ;
      private string AV12rubyEmulator ;
      private string AV11rubyDevice ;
      private string AV8error ;
      private string AV9message ;
      private string AV7emulatorDevice ;
      private GXWebForm Form ;
      private IGxDataStore dsDefault ;
      private GXCombobox cmbavRubydevice ;
      private GeneXus.Programs.wallet.SdtWalletInfo AV15walletInfo ;
      private GeneXus.Programs.wallet.SdtWalletInfo GXt_SdtWalletInfo1 ;
      private GeneXus.Programs.wallet.SdtRubyResult AV14rubyResult ;
      private GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor AV13rubyProcessor ;
      private msglist BackMsgLst ;
      private msglist LclMsgLst ;
   }

}
