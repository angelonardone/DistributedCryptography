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
   public class createwallet : GXDataArea
   {
      public createwallet( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public createwallet( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( )
      {
         ExecuteImpl();
      }

      protected override void ExecutePrivate( )
      {
         isStatic = false;
         webExecute();
      }

      protected override void createObjects( )
      {
         cmbavNetworktype = new GXCombobox();
         radavKeystorage = new GXRadio();
         cmbavRubydevice = new GXCombobox();
         cmbavTrezordevice = new GXCombobox();
         cmbavTrezorwallettype = new GXCombobox();
         cmbavJadedevice = new GXCombobox();
         cmbavJadewallettype = new GXCombobox();
         cmbavJadeoraclemode = new GXCombobox();
         chkavAuthenticator = new GXCheckbox();
         chkavShowauthenticatorcode = new GXCheckbox();
         cmbavMnemoniclanguage = new GXCombobox();
         cmbavMnemonicnumberwords = new GXCombobox();
      }

      protected void INITWEB( )
      {
         initialize_properties( ) ;
         if ( nGotPars == 0 )
         {
            entryPointCalled = false;
            gxfirstwebparm = GetNextPar( );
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
               gxfirstwebparm = GetNextPar( );
            }
            else if ( StringUtil.StrCmp(gxfirstwebparm, "gxfullajaxEvt") == 0 )
            {
               if ( ! IsValidAjaxCall( true) )
               {
                  GxWebError = 1;
                  return  ;
               }
               gxfirstwebparm = GetNextPar( );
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
         PA0K2( ) ;
         gxajaxcallmode = (short)((isAjaxCallMode( ) ? 1 : 0));
         if ( ( gxajaxcallmode == 0 ) && ( GxWebError == 0 ) )
         {
            START0K2( ) ;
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
         context.WriteHtmlTextNl( "<form id=\"MAINFORM\" autocomplete=\"off\" name=\"MAINFORM\" method=\"post\" tabindex=-1  class=\"form-horizontal Form\" data-gx-class=\"form-horizontal Form\" novalidate action=\""+formatLink("wallet.createwallet") +"\">") ;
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
      }

      protected void SendCloseFormHiddens( )
      {
         /* Send hidden variables. */
         /* Send saved values. */
         send_integrity_footer_hashes( ) ;
         GxWebStd.gx_hidden_field( context, "vFIRSTDEVICE", AV48firstDevice);
         GxWebStd.gx_boolean_hidden_field( context, "vCREATED", AV34created);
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
            WE0K2( ) ;
            context.WriteHtmlText( "</div>") ;
         }
      }

      public override void DispatchEvents( )
      {
         EVT0K2( ) ;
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
         return formatLink("wallet.createwallet")  ;
      }

      public override string GetPgmname( )
      {
         return "Wallet.CreateWallet" ;
      }

      public override string GetPgmdesc( )
      {
         return "Create Wallet" ;
      }

      protected void WB0K0( )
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
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavWalletname_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavWalletname_Internalname, "Wallet Name", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Multiple line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 8,'',false,'',0)\"";
            ClassString = "Attribute";
            StyleString = "";
            ClassString = "Attribute";
            StyleString = "";
            GxWebStd.gx_html_textarea( context, edtavWalletname_Internalname, StringUtil.RTrim( AV20walletName), "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,8);\"", 0, 1, edtavWalletname_Enabled, 0, 80, "chr", 3, "row", 0, StyleString, ClassString, "", "", "200", -1, 0, "", "", -1, true, "", "'"+""+"'"+",false,"+"'"+""+"'", 0, "", "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+cmbavNetworktype_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, cmbavNetworktype_Internalname, "Select Network Type", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 13,'',false,'',0)\"";
            /* ComboBox */
            GxWebStd.gx_combobox_ctrl1( context, cmbavNetworktype, cmbavNetworktype_Internalname, StringUtil.RTrim( AV15networkType), 1, cmbavNetworktype_Jsonclick, 0, "'"+""+"'"+",false,"+"'"+""+"'", "char", "", 1, cmbavNetworktype.Enabled, 0, 0, 0, "em", 0, "", "", "Attribute", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,13);\"", "", true, 0, "HLP_Wallet/CreateWallet.htm");
            cmbavNetworktype.CurrentValue = StringUtil.RTrim( AV15networkType);
            AssignProp("", false, cmbavNetworktype_Internalname, "Values", (string)(cmbavNetworktype.ToJavascriptSource()), true);
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+radavKeystorage_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, "", "Where the keys live", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Radio button */
            ClassString = "Attribute";
            StyleString = "";
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 18,'',false,'',0)\"";
            GxWebStd.gx_radio_ctrl( context, radavKeystorage, radavKeystorage_Internalname, StringUtil.RTrim( AV36keyStorage), "", 1, 1, 1, 1, StyleString, ClassString, "", "", 0, radavKeystorage_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", TempTags+" onclick="+"\""+"gx.evt.onchange(this, event);\""+" onblur=\""+""+";gx.evt.onblur(this,18);\"", "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", cmbavRubydevice.Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+cmbavRubydevice_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, cmbavRubydevice_Internalname, "Ruby device", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 23,'',false,'',0)\"";
            /* ComboBox */
            GxWebStd.gx_combobox_ctrl1( context, cmbavRubydevice, cmbavRubydevice_Internalname, StringUtil.RTrim( AV37rubyDevice), 1, cmbavRubydevice_Jsonclick, 0, "'"+""+"'"+",false,"+"'"+""+"'", "svchar", "", cmbavRubydevice.Visible, cmbavRubydevice.Enabled, 0, 0, 0, "em", 0, "", "", "Attribute", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,23);\"", "", true, 0, "HLP_Wallet/CreateWallet.htm");
            cmbavRubydevice.CurrentValue = StringUtil.RTrim( AV37rubyDevice);
            AssignProp("", false, cmbavRubydevice_Internalname, "Values", (string)(cmbavRubydevice.ToJavascriptSource()), true);
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 25,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttFindruby_Internalname, "", "Find Ruby", bttFindruby_Jsonclick, 5, "Find Ruby", "", StyleString, ClassString, bttFindruby_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"E\\'FIND RUBY\\'."+"'", TempTags, "", context.GetButtonType( ), "HLP_Wallet/CreateWallet.htm");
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
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 30,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavRubyemulator_Internalname, AV46rubyEmulator, StringUtil.RTrim( context.localUtil.Format( AV46rubyEmulator, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,30);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavRubyemulator_Jsonclick, 0, "Attribute", "", "", "", "", edtavRubyemulator_Visible, edtavRubyemulator_Enabled, 0, "text", "", 80, "chr", 1, "row", 100, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblRubyhelp_Internalname, "When you press Create Wallet, Ruby pairs with this wallet (its PIN oracle lives in this wallet) and asks you to create new words (write them down) or restore yours, and to choose its PIN. The words alone restore this wallet (no passphrase). The password protects this wallet file.", "", "", lblRubyhelp_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", lblRubyhelp_Visible, 1, 0, 0, "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", cmbavTrezordevice.Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+cmbavTrezordevice_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, cmbavTrezordevice_Internalname, "Trezor", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 38,'',false,'',0)\"";
            /* ComboBox */
            GxWebStd.gx_combobox_ctrl1( context, cmbavTrezordevice, cmbavTrezordevice_Internalname, StringUtil.RTrim( AV40trezorDevice), 1, cmbavTrezordevice_Jsonclick, 0, "'"+""+"'"+",false,"+"'"+""+"'", "svchar", "", cmbavTrezordevice.Visible, cmbavTrezordevice.Enabled, 0, 0, 0, "em", 0, "", "", "Attribute", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,38);\"", "", true, 0, "HLP_Wallet/CreateWallet.htm");
            cmbavTrezordevice.CurrentValue = StringUtil.RTrim( AV40trezorDevice);
            AssignProp("", false, cmbavTrezordevice_Internalname, "Values", (string)(cmbavTrezordevice.ToJavascriptSource()), true);
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 40,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttFindtrezor_Internalname, "", "Find Trezor", bttFindtrezor_Jsonclick, 5, "Find Trezor", "", StyleString, ClassString, bttFindtrezor_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"E\\'FIND TREZOR\\'."+"'", TempTags, "", context.GetButtonType( ), "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", edtavTrezoremulator_Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavTrezoremulator_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavTrezoremulator_Internalname, "Trezor emulator Bridge (RegTest), host:port", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 45,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavTrezoremulator_Internalname, AV44trezorEmulator, StringUtil.RTrim( context.localUtil.Format( AV44trezorEmulator, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,45);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavTrezoremulator_Jsonclick, 0, "Attribute", "", "", "", "", edtavTrezoremulator_Visible, edtavTrezoremulator_Enabled, 0, "text", "", 80, "chr", 1, "row", 100, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", cmbavTrezorwallettype.Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+cmbavTrezorwallettype_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, cmbavTrezorwallettype_Internalname, "Type of wallet", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 50,'',false,'',0)\"";
            /* ComboBox */
            GxWebStd.gx_combobox_ctrl1( context, cmbavTrezorwallettype, cmbavTrezorwallettype_Internalname, StringUtil.RTrim( AV43trezorWalletType), 1, cmbavTrezorwallettype_Jsonclick, 0, "'"+""+"'"+",false,"+"'"+""+"'", "char", "", cmbavTrezorwallettype.Visible, cmbavTrezorwallettype.Enabled, 0, 0, 0, "em", 0, "", "", "Attribute", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,50);\"", "", true, 0, "HLP_Wallet/CreateWallet.htm");
            cmbavTrezorwallettype.CurrentValue = StringUtil.RTrim( AV43trezorWalletType);
            AssignProp("", false, cmbavTrezorwallettype_Internalname, "Values", (string)(cmbavTrezorwallettype.ToJavascriptSource()), true);
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTrezorhelp_Internalname, "Set up the Trezor first in Trezor Suite (its words and its PIN), connect it and keep Trezor Suite open (it runs the Trezor Bridge; the old stand-alone Trezor Bridge is deprecated by Trezor: uninstall it). When you press Create Wallet this wallet reads the account of the chosen type from the Trezor: if it is locked, enter its PIN on the Trezor. Every payment is confirmed on the Trezor. The words alone restore this wallet (no passphrase). The password protects this wallet file.", "", "", lblTrezorhelp_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", lblTrezorhelp_Visible, 1, 0, 0, "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", cmbavJadedevice.Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+cmbavJadedevice_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, cmbavJadedevice_Internalname, "Jade", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 58,'',false,'',0)\"";
            /* ComboBox */
            GxWebStd.gx_combobox_ctrl1( context, cmbavJadedevice, cmbavJadedevice_Internalname, StringUtil.RTrim( AV50jadeDevice), 1, cmbavJadedevice_Jsonclick, 0, "'"+""+"'"+",false,"+"'"+""+"'", "svchar", "", cmbavJadedevice.Visible, cmbavJadedevice.Enabled, 0, 0, 0, "em", 0, "", "", "Attribute", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,58);\"", "", true, 0, "HLP_Wallet/CreateWallet.htm");
            cmbavJadedevice.CurrentValue = StringUtil.RTrim( AV50jadeDevice);
            AssignProp("", false, cmbavJadedevice_Internalname, "Values", (string)(cmbavJadedevice.ToJavascriptSource()), true);
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 60,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttFindjade_Internalname, "", "Find Jade", bttFindjade_Jsonclick, 5, "Find Jade", "", StyleString, ClassString, bttFindjade_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"E\\'FIND JADE\\'."+"'", TempTags, "", context.GetButtonType( ), "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", edtavJadeemulator_Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavJadeemulator_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavJadeemulator_Internalname, "Jade emulator (RegTest), host:port", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 65,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavJadeemulator_Internalname, AV51jadeEmulator, StringUtil.RTrim( context.localUtil.Format( AV51jadeEmulator, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,65);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavJadeemulator_Jsonclick, 0, "Attribute", "", "", "", "", edtavJadeemulator_Visible, edtavJadeemulator_Enabled, 0, "text", "", 80, "chr", 1, "row", 100, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", cmbavJadewallettype.Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+cmbavJadewallettype_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, cmbavJadewallettype_Internalname, "Type of wallet", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 70,'',false,'',0)\"";
            /* ComboBox */
            GxWebStd.gx_combobox_ctrl1( context, cmbavJadewallettype, cmbavJadewallettype_Internalname, StringUtil.RTrim( AV56jadeWalletType), 1, cmbavJadewallettype_Jsonclick, 0, "'"+""+"'"+",false,"+"'"+""+"'", "char", "", cmbavJadewallettype.Visible, cmbavJadewallettype.Enabled, 0, 0, 0, "em", 0, "", "", "Attribute", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,70);\"", "", true, 0, "HLP_Wallet/CreateWallet.htm");
            cmbavJadewallettype.CurrentValue = StringUtil.RTrim( AV56jadeWalletType);
            AssignProp("", false, cmbavJadewallettype_Internalname, "Values", (string)(cmbavJadewallettype.ToJavascriptSource()), true);
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", cmbavJadeoraclemode.Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+cmbavJadeoraclemode_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, cmbavJadeoraclemode_Internalname, "PIN oracle of the Jade", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 75,'',false,'',0)\"";
            /* ComboBox */
            GxWebStd.gx_combobox_ctrl1( context, cmbavJadeoraclemode, cmbavJadeoraclemode_Internalname, StringUtil.RTrim( AV53jadeOracleMode), 1, cmbavJadeoraclemode_Jsonclick, 0, "'"+""+"'"+",false,"+"'"+""+"'", "char", "", cmbavJadeoraclemode.Visible, cmbavJadeoraclemode.Enabled, 0, 0, 0, "em", 0, "", "", "Attribute", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,75);\"", "", true, 0, "HLP_Wallet/CreateWallet.htm");
            cmbavJadeoraclemode.CurrentValue = StringUtil.RTrim( AV53jadeOracleMode);
            AssignProp("", false, cmbavJadeoraclemode_Internalname, "Values", (string)(cmbavJadeoraclemode.ToJavascriptSource()), true);
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblJadeoraclewarning_Internalname, "The oracle of this wallet: the Jade checks its PIN with this wallet, without internet. The Jade accepts a new oracle only when it has no PIN: if your Jade is already set up, first reset it on the Jade (Options > Device > Factory Reset) - make sure you have its recovery words - then press Create Wallet and restore the Jade from its words. Then only this wallet file can unlock this Jade: keep a backup of the file.", "", "", lblJadeoraclewarning_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", lblJadeoraclewarning_Visible, 1, 0, 0, "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblJadehelp_Internalname, "An official Jade (Blockstream firmware), connected by USB; close Blockstream Green while you use it. When you press Create Wallet: on a new Jade, create its words (write them down) or restore yours and choose its PIN; then enter the PIN on the Jade, and confirm once the Key Export (BIP85 index 17475): the utility keys of this wallet (login, chat, files) come from it and are kept in this wallet file, protected by the password. Every payment is confirmed on the Jade. The words alone restore this wallet (no passphrase).", "", "", lblJadehelp_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", lblJadehelp_Visible, 1, 0, 0, "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavNewpass_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavNewpass_Internalname, "New Password", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 86,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavNewpass_Internalname, StringUtil.RTrim( AV16newPass), StringUtil.RTrim( context.localUtil.Format( AV16newPass, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,86);\""+" "+"data-gx-password-reveal"+" ", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavNewpass_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtavNewpass_Enabled, 0, "text", "", 80, "chr", 1, "row", 100, -1, 0, 0, 0, 0, -1, true, "", "start", true, "", "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavNewpassconfirm_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavNewpassconfirm_Internalname, "Confirm Password", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 91,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavNewpassconfirm_Internalname, StringUtil.RTrim( AV17newPassConfirm), StringUtil.RTrim( context.localUtil.Format( AV17newPassConfirm, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,91);\""+" "+"data-gx-password-reveal"+" ", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavNewpassconfirm_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtavNewpassconfirm_Enabled, 0, "text", "", 80, "chr", 1, "row", 100, -1, 0, 0, 0, 0, -1, true, "", "start", true, "", "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+chkavAuthenticator_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, chkavAuthenticator_Internalname, "Use 2FA (authenticator) for extra security", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Check box */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 96,'',false,'',0)\"";
            ClassString = "Attribute";
            StyleString = "";
            GxWebStd.gx_checkbox_ctrl( context, chkavAuthenticator_Internalname, StringUtil.BoolToStr( AV23authenticator), "", "Use 2FA (authenticator) for extra security", 1, chkavAuthenticator.Enabled, "true", "", StyleString, ClassString, "", "", TempTags+" onclick="+"\"gx.fn.checkboxClick(96, this, 'true', 'false',"+"''"+");"+"gx.evt.onchange(this, event);\""+" onblur=\""+""+";gx.evt.onblur(this,96);\"");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", imgavQrcode_Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+imgavQrcode_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, "", "Scan this code with your Authenticator's App", "col-xs-12 ImageLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 gx-attribute", "start", "top", "", "", "div");
            /* Static Bitmap Variable */
            ClassString = "Image" + " " + ((StringUtil.StrCmp(imgavQrcode_gximage, "")==0) ? "" : "GX_Image_"+imgavQrcode_gximage+"_Class");
            StyleString = "";
            AV24qrcode_IsBlob = (bool)((String.IsNullOrEmpty(StringUtil.RTrim( AV24qrcode))&&String.IsNullOrEmpty(StringUtil.RTrim( AV57Qrcode_GXI)))||!String.IsNullOrEmpty(StringUtil.RTrim( AV24qrcode)));
            sImgUrl = (String.IsNullOrEmpty(StringUtil.RTrim( AV24qrcode)) ? AV57Qrcode_GXI : context.PathToRelativeUrl( AV24qrcode));
            GxWebStd.gx_bitmap( context, imgavQrcode_Internalname, sImgUrl, "", "", "", context.GetTheme( ), imgavQrcode_Visible, 0, "", "", 0, -1, 0, "", 0, "", 0, 0, 0, "", "", StyleString, ClassString, "", "", "", "", "", "", "", 1, AV24qrcode_IsBlob, false, context.GetImageSrcSet( sImgUrl), "none", "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", chkavShowauthenticatorcode.Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+chkavShowauthenticatorcode_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, chkavShowauthenticatorcode_Internalname, "Show Authenticator Code", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Check box */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 106,'',false,'',0)\"";
            ClassString = "Attribute";
            StyleString = "";
            GxWebStd.gx_checkbox_ctrl( context, chkavShowauthenticatorcode_Internalname, StringUtil.BoolToStr( AV28showAuthenticatorCode), "", "Show Authenticator Code", chkavShowauthenticatorcode.Visible, chkavShowauthenticatorcode.Enabled, "true", "", StyleString, ClassString, "", "", TempTags+" onclick="+"\"gx.fn.checkboxClick(106, this, 'true', 'false',"+"''"+");"+"gx.evt.onchange(this, event);\""+" onblur=\""+""+";gx.evt.onblur(this,106);\"");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", edtavBase32string_Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavBase32string_Internalname+"\"", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 111,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavBase32string_Internalname, StringUtil.RTrim( AV27base32String), StringUtil.RTrim( context.localUtil.Format( AV27base32String, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,111);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavBase32string_Jsonclick, 0, "Attribute", "", "", "", "", edtavBase32string_Visible, edtavBase32string_Enabled, 0, "text", "", 80, "chr", 1, "row", 120, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", cmbavMnemoniclanguage.Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+cmbavMnemoniclanguage_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, cmbavMnemoniclanguage_Internalname, "Select you Language", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 116,'',false,'',0)\"";
            /* ComboBox */
            GxWebStd.gx_combobox_ctrl1( context, cmbavMnemoniclanguage, cmbavMnemoniclanguage_Internalname, StringUtil.Trim( StringUtil.Str( (decimal)(AV12mnemonicLanguage), 4, 0)), 1, cmbavMnemoniclanguage_Jsonclick, 0, "'"+""+"'"+",false,"+"'"+""+"'", "int", "", cmbavMnemoniclanguage.Visible, cmbavMnemoniclanguage.Enabled, 0, 0, 0, "em", 0, "", "", "Attribute", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,116);\"", "", true, 0, "HLP_Wallet/CreateWallet.htm");
            cmbavMnemoniclanguage.CurrentValue = StringUtil.Trim( StringUtil.Str( (decimal)(AV12mnemonicLanguage), 4, 0));
            AssignProp("", false, cmbavMnemoniclanguage_Internalname, "Values", (string)(cmbavMnemoniclanguage.ToJavascriptSource()), true);
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", cmbavMnemonicnumberwords.Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+cmbavMnemonicnumberwords_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, cmbavMnemonicnumberwords_Internalname, "Number of Mnemonic Words", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 121,'',false,'',0)\"";
            /* ComboBox */
            GxWebStd.gx_combobox_ctrl1( context, cmbavMnemonicnumberwords, cmbavMnemonicnumberwords_Internalname, StringUtil.Trim( StringUtil.Str( (decimal)(AV13mnemonicNumberWords), 4, 0)), 1, cmbavMnemonicnumberwords_Jsonclick, 0, "'"+""+"'"+",false,"+"'"+""+"'", "int", "", cmbavMnemonicnumberwords.Visible, cmbavMnemonicnumberwords.Enabled, 0, 0, 0, "em", 0, "", "", "Attribute", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,121);\"", "", true, 0, "HLP_Wallet/CreateWallet.htm");
            cmbavMnemonicnumberwords.CurrentValue = StringUtil.Trim( StringUtil.Str( (decimal)(AV13mnemonicNumberWords), 4, 0));
            AssignProp("", false, cmbavMnemonicnumberwords_Internalname, "Values", (string)(cmbavMnemonicnumberwords.ToJavascriptSource()), true);
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", edtavMnemonictext_Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavMnemonictext_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavMnemonictext_Internalname, "Mnemonic Text (seed)", "col-sm-3 AttSubTitleLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Multiple line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 126,'',false,'',0)\"";
            ClassString = "AttSubTitle";
            StyleString = "";
            ClassString = "AttSubTitle";
            StyleString = "";
            GxWebStd.gx_html_textarea( context, edtavMnemonictext_Internalname, AV14MnemonicText, "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,126);\"", 0, edtavMnemonictext_Visible, edtavMnemonictext_Enabled, 0, 80, "chr", 10, "row", 0, StyleString, ClassString, "", "", "2097152", -1, 0, "", "", -1, true, "", "'"+""+"'"+",false,"+"'"+""+"'", 0, "", "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTxt1_Internalname, lblTxt1_Caption, "", "", lblTxt1_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", lblTxt1_Visible, 1, 0, 1, "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 132,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttCreatewallet_Internalname, "", "Create Wallet", bttCreatewallet_Jsonclick, 5, "Create Wallet", "", StyleString, ClassString, bttCreatewallet_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"E\\'CREATE WALLET\\'."+"'", TempTags, "", context.GetButtonType( ), "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "end", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 134,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttCancel_Internalname, "", "Cancel and close", bttCancel_Jsonclick, 5, "Cancel and close", "", StyleString, ClassString, 1, 1, "standard", "'"+""+"'"+",false,"+"'"+"E\\'CANCEL AND CLOSE\\'."+"'", TempTags, "", context.GetButtonType( ), "HLP_Wallet/CreateWallet.htm");
            GxWebStd.gx_div_end( context, "end", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
         }
         wbLoad = true;
      }

      protected void START0K2( )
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
         Form.Meta.addItem("description", "Create Wallet", 0) ;
         context.wjLoc = "";
         context.nUserReturn = 0;
         context.wbHandled = 0;
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
         }
         wbErr = false;
         STRUP0K0( ) ;
      }

      protected void WS0K2( )
      {
         START0K2( ) ;
         EVT0K2( ) ;
      }

      protected void EVT0K2( )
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
                              E110K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "VNETWORKTYPE.CONTROLVALUECHANGED") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              E120K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "VRUBYEMULATOR.CONTROLVALUECHANGED") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              E130K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "VTREZOREMULATOR.CONTROLVALUECHANGED") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              E140K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "VJADEEMULATOR.CONTROLVALUECHANGED") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              E150K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "VKEYSTORAGE.CONTROLVALUECHANGED") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              E160K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "'FIND RUBY'") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: 'Find Ruby' */
                              E170K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "'FIND TREZOR'") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: 'Find Trezor' */
                              E180K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "'FIND JADE'") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: 'Find Jade' */
                              E190K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "VMNEMONICNUMBERWORDS.CONTROLVALUECHANGED") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              E200K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "'CREATE WALLET'") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: 'Create Wallet' */
                              E210K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "'CANCEL AND CLOSE'") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: 'Cancel and close' */
                              E220K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "VAUTHENTICATOR.CONTROLVALUECHANGED") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              E230K2 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "LOAD") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: Load */
                              E240K2 ();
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

      protected void WE0K2( )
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

      protected void PA0K2( )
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
               GX_FocusControl = edtavWalletname_Internalname;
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
         if ( cmbavNetworktype.ItemCount > 0 )
         {
            AV15networkType = cmbavNetworktype.getValidValue(AV15networkType);
            AssignAttri("", false, "AV15networkType", AV15networkType);
         }
         if ( context.isAjaxRequest( ) )
         {
            cmbavNetworktype.CurrentValue = StringUtil.RTrim( AV15networkType);
            AssignProp("", false, cmbavNetworktype_Internalname, "Values", cmbavNetworktype.ToJavascriptSource(), true);
         }
         AV36keyStorage = StringUtil.RTrim( AV36keyStorage);
         AssignAttri("", false, "AV36keyStorage", AV36keyStorage);
         if ( cmbavRubydevice.ItemCount > 0 )
         {
            AV37rubyDevice = cmbavRubydevice.getValidValue(AV37rubyDevice);
            AssignAttri("", false, "AV37rubyDevice", AV37rubyDevice);
         }
         if ( context.isAjaxRequest( ) )
         {
            cmbavRubydevice.CurrentValue = StringUtil.RTrim( AV37rubyDevice);
            AssignProp("", false, cmbavRubydevice_Internalname, "Values", cmbavRubydevice.ToJavascriptSource(), true);
         }
         if ( cmbavTrezordevice.ItemCount > 0 )
         {
            AV40trezorDevice = cmbavTrezordevice.getValidValue(AV40trezorDevice);
            AssignAttri("", false, "AV40trezorDevice", AV40trezorDevice);
         }
         if ( context.isAjaxRequest( ) )
         {
            cmbavTrezordevice.CurrentValue = StringUtil.RTrim( AV40trezorDevice);
            AssignProp("", false, cmbavTrezordevice_Internalname, "Values", cmbavTrezordevice.ToJavascriptSource(), true);
         }
         if ( cmbavTrezorwallettype.ItemCount > 0 )
         {
            AV43trezorWalletType = cmbavTrezorwallettype.getValidValue(AV43trezorWalletType);
            AssignAttri("", false, "AV43trezorWalletType", AV43trezorWalletType);
         }
         if ( context.isAjaxRequest( ) )
         {
            cmbavTrezorwallettype.CurrentValue = StringUtil.RTrim( AV43trezorWalletType);
            AssignProp("", false, cmbavTrezorwallettype_Internalname, "Values", cmbavTrezorwallettype.ToJavascriptSource(), true);
         }
         if ( cmbavJadedevice.ItemCount > 0 )
         {
            AV50jadeDevice = cmbavJadedevice.getValidValue(AV50jadeDevice);
            AssignAttri("", false, "AV50jadeDevice", AV50jadeDevice);
         }
         if ( context.isAjaxRequest( ) )
         {
            cmbavJadedevice.CurrentValue = StringUtil.RTrim( AV50jadeDevice);
            AssignProp("", false, cmbavJadedevice_Internalname, "Values", cmbavJadedevice.ToJavascriptSource(), true);
         }
         if ( cmbavJadewallettype.ItemCount > 0 )
         {
            AV56jadeWalletType = cmbavJadewallettype.getValidValue(AV56jadeWalletType);
            AssignAttri("", false, "AV56jadeWalletType", AV56jadeWalletType);
         }
         if ( context.isAjaxRequest( ) )
         {
            cmbavJadewallettype.CurrentValue = StringUtil.RTrim( AV56jadeWalletType);
            AssignProp("", false, cmbavJadewallettype_Internalname, "Values", cmbavJadewallettype.ToJavascriptSource(), true);
         }
         if ( cmbavJadeoraclemode.ItemCount > 0 )
         {
            AV53jadeOracleMode = cmbavJadeoraclemode.getValidValue(AV53jadeOracleMode);
            AssignAttri("", false, "AV53jadeOracleMode", AV53jadeOracleMode);
         }
         if ( context.isAjaxRequest( ) )
         {
            cmbavJadeoraclemode.CurrentValue = StringUtil.RTrim( AV53jadeOracleMode);
            AssignProp("", false, cmbavJadeoraclemode_Internalname, "Values", cmbavJadeoraclemode.ToJavascriptSource(), true);
         }
         AV23authenticator = StringUtil.StrToBool( StringUtil.BoolToStr( AV23authenticator));
         AssignAttri("", false, "AV23authenticator", AV23authenticator);
         AV28showAuthenticatorCode = StringUtil.StrToBool( StringUtil.BoolToStr( AV28showAuthenticatorCode));
         AssignAttri("", false, "AV28showAuthenticatorCode", AV28showAuthenticatorCode);
         if ( cmbavMnemoniclanguage.ItemCount > 0 )
         {
            AV12mnemonicLanguage = (short)(Math.Round(NumberUtil.Val( cmbavMnemoniclanguage.getValidValue(StringUtil.Trim( StringUtil.Str( (decimal)(AV12mnemonicLanguage), 4, 0))), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "AV12mnemonicLanguage", StringUtil.LTrimStr( (decimal)(AV12mnemonicLanguage), 4, 0));
         }
         if ( context.isAjaxRequest( ) )
         {
            cmbavMnemoniclanguage.CurrentValue = StringUtil.Trim( StringUtil.Str( (decimal)(AV12mnemonicLanguage), 4, 0));
            AssignProp("", false, cmbavMnemoniclanguage_Internalname, "Values", cmbavMnemoniclanguage.ToJavascriptSource(), true);
         }
         if ( cmbavMnemonicnumberwords.ItemCount > 0 )
         {
            AV13mnemonicNumberWords = (short)(Math.Round(NumberUtil.Val( cmbavMnemonicnumberwords.getValidValue(StringUtil.Trim( StringUtil.Str( (decimal)(AV13mnemonicNumberWords), 4, 0))), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "AV13mnemonicNumberWords", StringUtil.LTrimStr( (decimal)(AV13mnemonicNumberWords), 4, 0));
         }
         if ( context.isAjaxRequest( ) )
         {
            cmbavMnemonicnumberwords.CurrentValue = StringUtil.Trim( StringUtil.Str( (decimal)(AV13mnemonicNumberWords), 4, 0));
            AssignProp("", false, cmbavMnemonicnumberwords_Internalname, "Values", cmbavMnemonicnumberwords.ToJavascriptSource(), true);
         }
      }

      public void Refresh( )
      {
         send_integrity_hashes( ) ;
         RF0K2( ) ;
         if ( isFullAjaxMode( ) )
         {
            send_integrity_footer_hashes( ) ;
         }
      }

      protected void initialize_formulas( )
      {
         /* GeneXus formulas. */
         edtavBase32string_Enabled = 0;
         AssignProp("", false, edtavBase32string_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtavBase32string_Enabled), 5, 0), true);
         edtavMnemonictext_Enabled = 0;
         AssignProp("", false, edtavMnemonictext_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtavMnemonictext_Enabled), 5, 0), true);
      }

      protected void RF0K2( )
      {
         initialize_formulas( ) ;
         clear_multi_value_controls( ) ;
         gxdyncontrolsrefreshing = true;
         fix_multi_value_controls( ) ;
         gxdyncontrolsrefreshing = false;
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            /* Execute user event: Load */
            E240K2 ();
            WB0K0( ) ;
         }
      }

      protected void send_integrity_lvl_hashes0K2( )
      {
      }

      protected void before_start_formulas( )
      {
         edtavBase32string_Enabled = 0;
         AssignProp("", false, edtavBase32string_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtavBase32string_Enabled), 5, 0), true);
         edtavMnemonictext_Enabled = 0;
         AssignProp("", false, edtavMnemonictext_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtavMnemonictext_Enabled), 5, 0), true);
         fix_multi_value_controls( ) ;
      }

      protected void STRUP0K0( )
      {
         /* Before Start, stand alone formulas. */
         before_start_formulas( ) ;
         /* Execute Start event if defined. */
         context.wbGlbDoneStart = 0;
         /* Execute user event: Start */
         E110K2 ();
         context.wbGlbDoneStart = 1;
         /* After Start, stand alone formulas. */
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
            /* Read saved SDTs. */
            /* Read saved values. */
            /* Read variables values. */
            AV20walletName = cgiGet( edtavWalletname_Internalname);
            AssignAttri("", false, "AV20walletName", AV20walletName);
            cmbavNetworktype.CurrentValue = cgiGet( cmbavNetworktype_Internalname);
            AV15networkType = cgiGet( cmbavNetworktype_Internalname);
            AssignAttri("", false, "AV15networkType", AV15networkType);
            AV36keyStorage = cgiGet( radavKeystorage_Internalname);
            AssignAttri("", false, "AV36keyStorage", AV36keyStorage);
            cmbavRubydevice.CurrentValue = cgiGet( cmbavRubydevice_Internalname);
            AV37rubyDevice = cgiGet( cmbavRubydevice_Internalname);
            AssignAttri("", false, "AV37rubyDevice", AV37rubyDevice);
            AV46rubyEmulator = cgiGet( edtavRubyemulator_Internalname);
            AssignAttri("", false, "AV46rubyEmulator", AV46rubyEmulator);
            cmbavTrezordevice.CurrentValue = cgiGet( cmbavTrezordevice_Internalname);
            AV40trezorDevice = cgiGet( cmbavTrezordevice_Internalname);
            AssignAttri("", false, "AV40trezorDevice", AV40trezorDevice);
            AV44trezorEmulator = cgiGet( edtavTrezoremulator_Internalname);
            AssignAttri("", false, "AV44trezorEmulator", AV44trezorEmulator);
            cmbavTrezorwallettype.CurrentValue = cgiGet( cmbavTrezorwallettype_Internalname);
            AV43trezorWalletType = cgiGet( cmbavTrezorwallettype_Internalname);
            AssignAttri("", false, "AV43trezorWalletType", AV43trezorWalletType);
            cmbavJadedevice.CurrentValue = cgiGet( cmbavJadedevice_Internalname);
            AV50jadeDevice = cgiGet( cmbavJadedevice_Internalname);
            AssignAttri("", false, "AV50jadeDevice", AV50jadeDevice);
            AV51jadeEmulator = cgiGet( edtavJadeemulator_Internalname);
            AssignAttri("", false, "AV51jadeEmulator", AV51jadeEmulator);
            cmbavJadewallettype.CurrentValue = cgiGet( cmbavJadewallettype_Internalname);
            AV56jadeWalletType = cgiGet( cmbavJadewallettype_Internalname);
            AssignAttri("", false, "AV56jadeWalletType", AV56jadeWalletType);
            cmbavJadeoraclemode.CurrentValue = cgiGet( cmbavJadeoraclemode_Internalname);
            AV53jadeOracleMode = cgiGet( cmbavJadeoraclemode_Internalname);
            AssignAttri("", false, "AV53jadeOracleMode", AV53jadeOracleMode);
            AV16newPass = cgiGet( edtavNewpass_Internalname);
            AssignAttri("", false, "AV16newPass", AV16newPass);
            AV17newPassConfirm = cgiGet( edtavNewpassconfirm_Internalname);
            AssignAttri("", false, "AV17newPassConfirm", AV17newPassConfirm);
            AV23authenticator = StringUtil.StrToBool( cgiGet( chkavAuthenticator_Internalname));
            AssignAttri("", false, "AV23authenticator", AV23authenticator);
            AV24qrcode = cgiGet( imgavQrcode_Internalname);
            AV28showAuthenticatorCode = StringUtil.StrToBool( cgiGet( chkavShowauthenticatorcode_Internalname));
            AssignAttri("", false, "AV28showAuthenticatorCode", AV28showAuthenticatorCode);
            AV27base32String = cgiGet( edtavBase32string_Internalname);
            AssignAttri("", false, "AV27base32String", AV27base32String);
            cmbavMnemoniclanguage.CurrentValue = cgiGet( cmbavMnemoniclanguage_Internalname);
            AV12mnemonicLanguage = (short)(Math.Round(NumberUtil.Val( cgiGet( cmbavMnemoniclanguage_Internalname), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "AV12mnemonicLanguage", StringUtil.LTrimStr( (decimal)(AV12mnemonicLanguage), 4, 0));
            cmbavMnemonicnumberwords.CurrentValue = cgiGet( cmbavMnemonicnumberwords_Internalname);
            AV13mnemonicNumberWords = (short)(Math.Round(NumberUtil.Val( cgiGet( cmbavMnemonicnumberwords_Internalname), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "AV13mnemonicNumberWords", StringUtil.LTrimStr( (decimal)(AV13mnemonicNumberWords), 4, 0));
            AV14MnemonicText = cgiGet( edtavMnemonictext_Internalname);
            AssignAttri("", false, "AV14MnemonicText", AV14MnemonicText);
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
         E110K2 ();
         if (returnInSub) return;
      }

      protected void E110K2( )
      {
         /* Start Routine */
         returnInSub = false;
         lblTxt1_Visible = 0;
         AssignProp("", false, lblTxt1_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblTxt1_Visible), 5, 0), true);
         imgavQrcode_Visible = 0;
         AssignProp("", false, imgavQrcode_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(imgavQrcode_Visible), 5, 0), true);
         bttCreatewallet_Visible = 0;
         AssignProp("", false, bttCreatewallet_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttCreatewallet_Visible), 5, 0), true);
         AV23authenticator = false;
         AssignAttri("", false, "AV23authenticator", AV23authenticator);
         chkavShowauthenticatorcode.Visible = 0;
         AssignProp("", false, chkavShowauthenticatorcode_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(chkavShowauthenticatorcode.Visible), 5, 0), true);
         edtavBase32string_Visible = 0;
         AssignProp("", false, edtavBase32string_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavBase32string_Visible), 5, 0), true);
         AV36keyStorage = "Software";
         AssignAttri("", false, "AV36keyStorage", AV36keyStorage);
         AV46rubyEmulator = "127.0.0.1:30121";
         AssignAttri("", false, "AV46rubyEmulator", AV46rubyEmulator);
         AV44trezorEmulator = "127.0.0.1:21328";
         AssignAttri("", false, "AV44trezorEmulator", AV44trezorEmulator);
         AV51jadeEmulator = "127.0.0.1:30160";
         AssignAttri("", false, "AV51jadeEmulator", AV51jadeEmulator);
         /* Execute user subroutine: 'SHOW KEY STORAGE' */
         S112 ();
         if (returnInSub) return;
      }

      protected void E120K2( )
      {
         /* Networktype_Controlvaluechanged Routine */
         returnInSub = false;
         /* Execute user subroutine: 'SHOW KEY STORAGE' */
         S112 ();
         if (returnInSub) return;
         if ( StringUtil.StrCmp(AV36keyStorage, "Ruby") == 0 )
         {
            /* Execute user subroutine: 'FIND RUBY' */
            S122 ();
            if (returnInSub) return;
         }
         if ( StringUtil.StrCmp(AV36keyStorage, "Trezor") == 0 )
         {
            /* Execute user subroutine: 'FIND TREZOR' */
            S132 ();
            if (returnInSub) return;
         }
         if ( StringUtil.StrCmp(AV36keyStorage, "Jade") == 0 )
         {
            /* Execute user subroutine: 'FIND JADE' */
            S142 ();
            if (returnInSub) return;
         }
         /*  Sending Event outputs  */
         cmbavRubydevice.CurrentValue = StringUtil.RTrim( AV37rubyDevice);
         AssignProp("", false, cmbavRubydevice_Internalname, "Values", cmbavRubydevice.ToJavascriptSource(), true);
         cmbavTrezordevice.CurrentValue = StringUtil.RTrim( AV40trezorDevice);
         AssignProp("", false, cmbavTrezordevice_Internalname, "Values", cmbavTrezordevice.ToJavascriptSource(), true);
         cmbavJadedevice.CurrentValue = StringUtil.RTrim( AV50jadeDevice);
         AssignProp("", false, cmbavJadedevice_Internalname, "Values", cmbavJadedevice.ToJavascriptSource(), true);
      }

      protected void E130K2( )
      {
         /* Rubyemulator_Controlvaluechanged Routine */
         returnInSub = false;
         /* Execute user subroutine: 'FIND RUBY' */
         S122 ();
         if (returnInSub) return;
         /*  Sending Event outputs  */
         cmbavRubydevice.CurrentValue = StringUtil.RTrim( AV37rubyDevice);
         AssignProp("", false, cmbavRubydevice_Internalname, "Values", cmbavRubydevice.ToJavascriptSource(), true);
      }

      protected void E140K2( )
      {
         /* Trezoremulator_Controlvaluechanged Routine */
         returnInSub = false;
         /* Execute user subroutine: 'FIND TREZOR' */
         S132 ();
         if (returnInSub) return;
         /*  Sending Event outputs  */
         cmbavTrezordevice.CurrentValue = StringUtil.RTrim( AV40trezorDevice);
         AssignProp("", false, cmbavTrezordevice_Internalname, "Values", cmbavTrezordevice.ToJavascriptSource(), true);
      }

      protected void E150K2( )
      {
         /* Jadeemulator_Controlvaluechanged Routine */
         returnInSub = false;
         /* Execute user subroutine: 'FIND JADE' */
         S142 ();
         if (returnInSub) return;
         /*  Sending Event outputs  */
         cmbavJadedevice.CurrentValue = StringUtil.RTrim( AV50jadeDevice);
         AssignProp("", false, cmbavJadedevice_Internalname, "Values", cmbavJadedevice.ToJavascriptSource(), true);
      }

      protected void E160K2( )
      {
         /* Keystorage_Controlvaluechanged Routine */
         returnInSub = false;
         /* Execute user subroutine: 'SHOW KEY STORAGE' */
         S112 ();
         if (returnInSub) return;
         if ( StringUtil.StrCmp(AV36keyStorage, "Ruby") == 0 )
         {
            /* Execute user subroutine: 'FIND RUBY' */
            S122 ();
            if (returnInSub) return;
         }
         if ( StringUtil.StrCmp(AV36keyStorage, "Trezor") == 0 )
         {
            /* Execute user subroutine: 'TREZOR TYPES' */
            S152 ();
            if (returnInSub) return;
            /* Execute user subroutine: 'FIND TREZOR' */
            S132 ();
            if (returnInSub) return;
         }
         if ( StringUtil.StrCmp(AV36keyStorage, "Jade") == 0 )
         {
            /* Execute user subroutine: 'JADE TYPES' */
            S162 ();
            if (returnInSub) return;
            /* Execute user subroutine: 'FIND JADE' */
            S142 ();
            if (returnInSub) return;
         }
         /*  Sending Event outputs  */
         cmbavRubydevice.CurrentValue = StringUtil.RTrim( AV37rubyDevice);
         AssignProp("", false, cmbavRubydevice_Internalname, "Values", cmbavRubydevice.ToJavascriptSource(), true);
         cmbavTrezorwallettype.CurrentValue = StringUtil.RTrim( AV43trezorWalletType);
         AssignProp("", false, cmbavTrezorwallettype_Internalname, "Values", cmbavTrezorwallettype.ToJavascriptSource(), true);
         cmbavTrezordevice.CurrentValue = StringUtil.RTrim( AV40trezorDevice);
         AssignProp("", false, cmbavTrezordevice_Internalname, "Values", cmbavTrezordevice.ToJavascriptSource(), true);
         cmbavJadewallettype.CurrentValue = StringUtil.RTrim( AV56jadeWalletType);
         AssignProp("", false, cmbavJadewallettype_Internalname, "Values", cmbavJadewallettype.ToJavascriptSource(), true);
         cmbavJadeoraclemode.CurrentValue = StringUtil.RTrim( AV53jadeOracleMode);
         AssignProp("", false, cmbavJadeoraclemode_Internalname, "Values", cmbavJadeoraclemode.ToJavascriptSource(), true);
         cmbavJadedevice.CurrentValue = StringUtil.RTrim( AV50jadeDevice);
         AssignProp("", false, cmbavJadedevice_Internalname, "Values", cmbavJadedevice.ToJavascriptSource(), true);
      }

      protected void E170K2( )
      {
         /* 'Find Ruby' Routine */
         returnInSub = false;
         /* Execute user subroutine: 'FIND RUBY' */
         S122 ();
         if (returnInSub) return;
         /*  Sending Event outputs  */
         cmbavRubydevice.CurrentValue = StringUtil.RTrim( AV37rubyDevice);
         AssignProp("", false, cmbavRubydevice_Internalname, "Values", cmbavRubydevice.ToJavascriptSource(), true);
      }

      protected void E180K2( )
      {
         /* 'Find Trezor' Routine */
         returnInSub = false;
         /* Execute user subroutine: 'FIND TREZOR' */
         S132 ();
         if (returnInSub) return;
         /*  Sending Event outputs  */
         cmbavTrezordevice.CurrentValue = StringUtil.RTrim( AV40trezorDevice);
         AssignProp("", false, cmbavTrezordevice_Internalname, "Values", cmbavTrezordevice.ToJavascriptSource(), true);
      }

      protected void E190K2( )
      {
         /* 'Find Jade' Routine */
         returnInSub = false;
         /* Execute user subroutine: 'FIND JADE' */
         S142 ();
         if (returnInSub) return;
         /*  Sending Event outputs  */
         cmbavJadedevice.CurrentValue = StringUtil.RTrim( AV50jadeDevice);
         AssignProp("", false, cmbavJadedevice_Internalname, "Values", cmbavJadedevice.ToJavascriptSource(), true);
      }

      protected void S112( )
      {
         /* 'SHOW KEY STORAGE' Routine */
         returnInSub = false;
         edtavRubyemulator_Visible = 0;
         AssignProp("", false, edtavRubyemulator_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavRubyemulator_Visible), 5, 0), true);
         edtavTrezoremulator_Visible = 0;
         AssignProp("", false, edtavTrezoremulator_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavTrezoremulator_Visible), 5, 0), true);
         cmbavTrezordevice.Visible = 0;
         AssignProp("", false, cmbavTrezordevice_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavTrezordevice.Visible), 5, 0), true);
         cmbavTrezorwallettype.Visible = 0;
         AssignProp("", false, cmbavTrezorwallettype_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavTrezorwallettype.Visible), 5, 0), true);
         bttFindtrezor_Visible = 0;
         AssignProp("", false, bttFindtrezor_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttFindtrezor_Visible), 5, 0), true);
         lblTrezorhelp_Visible = 0;
         AssignProp("", false, lblTrezorhelp_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblTrezorhelp_Visible), 5, 0), true);
         edtavJadeemulator_Visible = 0;
         AssignProp("", false, edtavJadeemulator_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavJadeemulator_Visible), 5, 0), true);
         cmbavJadedevice.Visible = 0;
         AssignProp("", false, cmbavJadedevice_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavJadedevice.Visible), 5, 0), true);
         cmbavJadewallettype.Visible = 0;
         AssignProp("", false, cmbavJadewallettype_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavJadewallettype.Visible), 5, 0), true);
         cmbavJadeoraclemode.Visible = 0;
         AssignProp("", false, cmbavJadeoraclemode_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavJadeoraclemode.Visible), 5, 0), true);
         bttFindjade_Visible = 0;
         AssignProp("", false, bttFindjade_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttFindjade_Visible), 5, 0), true);
         lblJadehelp_Visible = 0;
         AssignProp("", false, lblJadehelp_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblJadehelp_Visible), 5, 0), true);
         lblJadeoraclewarning_Visible = 0;
         AssignProp("", false, lblJadeoraclewarning_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblJadeoraclewarning_Visible), 5, 0), true);
         if ( ( StringUtil.StrCmp(AV36keyStorage, "Ruby") == 0 ) || ( StringUtil.StrCmp(AV36keyStorage, "Trezor") == 0 ) || ( StringUtil.StrCmp(AV36keyStorage, "Jade") == 0 ) )
         {
            cmbavMnemoniclanguage.Visible = 0;
            AssignProp("", false, cmbavMnemoniclanguage_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavMnemoniclanguage.Visible), 5, 0), true);
            cmbavMnemonicnumberwords.Visible = 0;
            AssignProp("", false, cmbavMnemonicnumberwords_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavMnemonicnumberwords.Visible), 5, 0), true);
            edtavMnemonictext_Visible = 0;
            AssignProp("", false, edtavMnemonictext_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavMnemonictext_Visible), 5, 0), true);
            lblTxt1_Visible = 0;
            AssignProp("", false, lblTxt1_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblTxt1_Visible), 5, 0), true);
            cmbavRubydevice.Visible = 0;
            AssignProp("", false, cmbavRubydevice_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavRubydevice.Visible), 5, 0), true);
            bttFindruby_Visible = 0;
            AssignProp("", false, bttFindruby_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttFindruby_Visible), 5, 0), true);
            lblRubyhelp_Visible = 0;
            AssignProp("", false, lblRubyhelp_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblRubyhelp_Visible), 5, 0), true);
            if ( StringUtil.StrCmp(AV36keyStorage, "Ruby") == 0 )
            {
               cmbavRubydevice.Visible = 1;
               AssignProp("", false, cmbavRubydevice_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavRubydevice.Visible), 5, 0), true);
               bttFindruby_Visible = 1;
               AssignProp("", false, bttFindruby_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttFindruby_Visible), 5, 0), true);
               lblRubyhelp_Visible = 1;
               AssignProp("", false, lblRubyhelp_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblRubyhelp_Visible), 5, 0), true);
               if ( StringUtil.StrCmp(AV15networkType, "RegTest") == 0 )
               {
                  edtavRubyemulator_Visible = 1;
                  AssignProp("", false, edtavRubyemulator_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavRubyemulator_Visible), 5, 0), true);
               }
            }
            if ( StringUtil.StrCmp(AV36keyStorage, "Trezor") == 0 )
            {
               cmbavTrezordevice.Visible = 1;
               AssignProp("", false, cmbavTrezordevice_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavTrezordevice.Visible), 5, 0), true);
               cmbavTrezorwallettype.Visible = 1;
               AssignProp("", false, cmbavTrezorwallettype_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavTrezorwallettype.Visible), 5, 0), true);
               bttFindtrezor_Visible = 1;
               AssignProp("", false, bttFindtrezor_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttFindtrezor_Visible), 5, 0), true);
               lblTrezorhelp_Visible = 1;
               AssignProp("", false, lblTrezorhelp_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblTrezorhelp_Visible), 5, 0), true);
               if ( StringUtil.StrCmp(AV15networkType, "RegTest") == 0 )
               {
                  edtavTrezoremulator_Visible = 1;
                  AssignProp("", false, edtavTrezoremulator_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavTrezoremulator_Visible), 5, 0), true);
               }
            }
            if ( StringUtil.StrCmp(AV36keyStorage, "Jade") == 0 )
            {
               cmbavJadedevice.Visible = 1;
               AssignProp("", false, cmbavJadedevice_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavJadedevice.Visible), 5, 0), true);
               cmbavJadewallettype.Visible = 1;
               AssignProp("", false, cmbavJadewallettype_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavJadewallettype.Visible), 5, 0), true);
               cmbavJadeoraclemode.Visible = 1;
               AssignProp("", false, cmbavJadeoraclemode_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavJadeoraclemode.Visible), 5, 0), true);
               bttFindjade_Visible = 1;
               AssignProp("", false, bttFindjade_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttFindjade_Visible), 5, 0), true);
               lblJadehelp_Visible = 1;
               AssignProp("", false, lblJadehelp_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblJadehelp_Visible), 5, 0), true);
               if ( StringUtil.StrCmp(StringUtil.Trim( AV53jadeOracleMode), "wallet") == 0 )
               {
                  lblJadeoraclewarning_Visible = 1;
                  AssignProp("", false, lblJadeoraclewarning_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblJadeoraclewarning_Visible), 5, 0), true);
               }
               if ( StringUtil.StrCmp(AV15networkType, "RegTest") == 0 )
               {
                  edtavJadeemulator_Visible = 1;
                  AssignProp("", false, edtavJadeemulator_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavJadeemulator_Visible), 5, 0), true);
               }
            }
            bttCreatewallet_Visible = 1;
            AssignProp("", false, bttCreatewallet_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttCreatewallet_Visible), 5, 0), true);
         }
         else
         {
            cmbavMnemoniclanguage.Visible = 1;
            AssignProp("", false, cmbavMnemoniclanguage_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavMnemoniclanguage.Visible), 5, 0), true);
            cmbavMnemonicnumberwords.Visible = 1;
            AssignProp("", false, cmbavMnemonicnumberwords_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavMnemonicnumberwords.Visible), 5, 0), true);
            edtavMnemonictext_Visible = 1;
            AssignProp("", false, edtavMnemonictext_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavMnemonictext_Visible), 5, 0), true);
            cmbavRubydevice.Visible = 0;
            AssignProp("", false, cmbavRubydevice_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(cmbavRubydevice.Visible), 5, 0), true);
            bttFindruby_Visible = 0;
            AssignProp("", false, bttFindruby_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttFindruby_Visible), 5, 0), true);
            lblRubyhelp_Visible = 0;
            AssignProp("", false, lblRubyhelp_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblRubyhelp_Visible), 5, 0), true);
            lblTxt1_Visible = 0;
            AssignProp("", false, lblTxt1_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblTxt1_Visible), 5, 0), true);
            bttCreatewallet_Visible = 0;
            AssignProp("", false, bttCreatewallet_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttCreatewallet_Visible), 5, 0), true);
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV14MnemonicText)) )
            {
               lblTxt1_Visible = 1;
               AssignProp("", false, lblTxt1_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblTxt1_Visible), 5, 0), true);
               bttCreatewallet_Visible = 1;
               AssignProp("", false, bttCreatewallet_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttCreatewallet_Visible), 5, 0), true);
            }
         }
      }

      protected void S152( )
      {
         /* 'TREZOR TYPES' Routine */
         returnInSub = false;
         cmbavTrezorwallettype.removeAllItems();
         cmbavTrezorwallettype.addItem("BIP84", "BIP84 (native SegWit, the default)", 0);
         cmbavTrezorwallettype.addItem("BIP86", "BIP86 (Taproot, deprecated)", 0);
         cmbavTrezorwallettype.addItem("BIP49", "BIP49 (Segwit P2SH)", 0);
         cmbavTrezorwallettype.addItem("BIP44", "BIP44 (Legacy)", 0);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV43trezorWalletType)) )
         {
            AV43trezorWalletType = "BIP84";
            AssignAttri("", false, "AV43trezorWalletType", AV43trezorWalletType);
         }
      }

      protected void S162( )
      {
         /* 'JADE TYPES' Routine */
         returnInSub = false;
         cmbavJadewallettype.removeAllItems();
         cmbavJadewallettype.addItem("BIP84", "BIP84 (native SegWit, the default)", 0);
         cmbavJadewallettype.addItem("BIP86", "BIP86 (Taproot, deprecated)", 0);
         cmbavJadewallettype.addItem("BIP49", "BIP49 (Segwit P2SH)", 0);
         cmbavJadewallettype.addItem("BIP44", "BIP44 (Legacy)", 0);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV56jadeWalletType)) )
         {
            AV56jadeWalletType = "BIP84";
            AssignAttri("", false, "AV56jadeWalletType", AV56jadeWalletType);
         }
         cmbavJadeoraclemode.removeAllItems();
         cmbavJadeoraclemode.addItem("blockstream", "Blockstream's PIN oracle (needs internet; the Jade as it is)", 0);
         cmbavJadeoraclemode.addItem("wallet", "The PIN oracle of this wallet (no internet; the Jade must be reset first)", 0);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV53jadeOracleMode)) )
         {
            AV53jadeOracleMode = "blockstream";
            AssignAttri("", false, "AV53jadeOracleMode", AV53jadeOracleMode);
         }
      }

      protected void S142( )
      {
         /* 'FIND JADE' Routine */
         returnInSub = false;
         cmbavJadedevice.removeAllItems();
         AV49found = 0;
         AV55jadeResult.FromJSonString(AV54jadeProcessor.finddevices(), null);
         AV52jadeError = StringUtil.Trim( AV55jadeResult.gxTpr_Error);
         AV35i = 1;
         while ( AV35i <= AV55jadeResult.gxTpr_Devices.Count )
         {
            cmbavJadedevice.addItem(StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV55jadeResult.gxTpr_Devices.Item(AV35i)).gxTpr_Device), StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV55jadeResult.gxTpr_Devices.Item(AV35i)).gxTpr_Version)+" on "+StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV55jadeResult.gxTpr_Devices.Item(AV35i)).gxTpr_Device)+" ("+StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV55jadeResult.gxTpr_Devices.Item(AV35i)).gxTpr_State)+")", 0);
            if ( AV49found == 0 )
            {
               AV48firstDevice = StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV55jadeResult.gxTpr_Devices.Item(AV35i)).gxTpr_Device);
               AssignAttri("", false, "AV48firstDevice", AV48firstDevice);
            }
            AV49found = (short)(AV49found+1);
            AV35i = (short)(AV35i+1);
         }
         if ( ( StringUtil.StrCmp(AV15networkType, "RegTest") == 0 ) && ! String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV51jadeEmulator))) )
         {
            AV55jadeResult.FromJSonString(AV54jadeProcessor.findemulators(StringUtil.Trim( AV51jadeEmulator)), null);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV52jadeError)) )
            {
               AV52jadeError = StringUtil.Trim( AV55jadeResult.gxTpr_Error);
            }
            AV35i = 1;
            while ( AV35i <= AV55jadeResult.gxTpr_Devices.Count )
            {
               cmbavJadedevice.addItem(StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV55jadeResult.gxTpr_Devices.Item(AV35i)).gxTpr_Device), StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV55jadeResult.gxTpr_Devices.Item(AV35i)).gxTpr_Version)+" ("+StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV55jadeResult.gxTpr_Devices.Item(AV35i)).gxTpr_State)+")", 0);
               if ( AV49found == 0 )
               {
                  AV48firstDevice = StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV55jadeResult.gxTpr_Devices.Item(AV35i)).gxTpr_Device);
                  AssignAttri("", false, "AV48firstDevice", AV48firstDevice);
               }
               AV49found = (short)(AV49found+1);
               AV35i = (short)(AV35i+1);
            }
         }
         if ( AV49found == 0 )
         {
            AV50jadeDevice = "";
            AssignAttri("", false, "AV50jadeDevice", AV50jadeDevice);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV52jadeError)) )
            {
               this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"warning",(string)"No Jade found",(string)"Connect the Jade by USB (close Blockstream Green if it is open) and press Find Jade"}, true);
            }
            else
            {
               this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"warning",(string)"No Jade found",(string)AV52jadeError}, true);
            }
         }
         else
         {
            AV50jadeDevice = AV48firstDevice;
            AssignAttri("", false, "AV50jadeDevice", AV50jadeDevice);
         }
      }

      protected void S132( )
      {
         /* 'FIND TREZOR' Routine */
         returnInSub = false;
         cmbavTrezordevice.removeAllItems();
         AV49found = 0;
         AV42trezorResult.FromJSonString(AV41trezorProcessor.finddevices(), null);
         AV45trezorError = StringUtil.Trim( AV42trezorResult.gxTpr_Error);
         AV35i = 1;
         while ( AV35i <= AV42trezorResult.gxTpr_Devices.Count )
         {
            cmbavTrezordevice.addItem(StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV42trezorResult.gxTpr_Devices.Item(AV35i)).gxTpr_Device), StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV42trezorResult.gxTpr_Devices.Item(AV35i)).gxTpr_Version)+" ("+StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV42trezorResult.gxTpr_Devices.Item(AV35i)).gxTpr_State)+")", 0);
            if ( AV49found == 0 )
            {
               AV48firstDevice = StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV42trezorResult.gxTpr_Devices.Item(AV35i)).gxTpr_Device);
               AssignAttri("", false, "AV48firstDevice", AV48firstDevice);
            }
            AV49found = (short)(AV49found+1);
            AV35i = (short)(AV35i+1);
         }
         if ( ( StringUtil.StrCmp(AV15networkType, "RegTest") == 0 ) && ! String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV44trezorEmulator))) )
         {
            AV42trezorResult.FromJSonString(AV41trezorProcessor.findemulators(StringUtil.Trim( AV44trezorEmulator)), null);
            AV35i = 1;
            while ( AV35i <= AV42trezorResult.gxTpr_Devices.Count )
            {
               cmbavTrezordevice.addItem(StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV42trezorResult.gxTpr_Devices.Item(AV35i)).gxTpr_Device), StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV42trezorResult.gxTpr_Devices.Item(AV35i)).gxTpr_Version)+" ("+StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV42trezorResult.gxTpr_Devices.Item(AV35i)).gxTpr_State)+")", 0);
               if ( AV49found == 0 )
               {
                  AV48firstDevice = StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV42trezorResult.gxTpr_Devices.Item(AV35i)).gxTpr_Device);
                  AssignAttri("", false, "AV48firstDevice", AV48firstDevice);
               }
               AV49found = (short)(AV49found+1);
               AV35i = (short)(AV35i+1);
            }
         }
         if ( AV49found == 0 )
         {
            AV40trezorDevice = "";
            AssignAttri("", false, "AV40trezorDevice", AV40trezorDevice);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV45trezorError)) )
            {
               this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"warning",(string)"No Trezor found",(string)"Connect the Trezor, open Trezor Suite (keep it open: it runs the Trezor Bridge) and press Find Trezor"}, true);
            }
            else
            {
               this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"warning",(string)"No Trezor found",(string)AV45trezorError}, true);
            }
         }
         else
         {
            AV40trezorDevice = AV48firstDevice;
            AssignAttri("", false, "AV40trezorDevice", AV40trezorDevice);
         }
      }

      protected void S122( )
      {
         /* 'FIND RUBY' Routine */
         returnInSub = false;
         cmbavRubydevice.removeAllItems();
         AV39rubyResult.FromJSonString(AV38rubyProcessor.finddevices(), null);
         AV35i = 1;
         while ( AV35i <= AV39rubyResult.gxTpr_Devices.Count )
         {
            cmbavRubydevice.addItem(StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV39rubyResult.gxTpr_Devices.Item(AV35i)).gxTpr_Device), "Ruby on "+StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV39rubyResult.gxTpr_Devices.Item(AV35i)).gxTpr_Device)+" ("+StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV39rubyResult.gxTpr_Devices.Item(AV35i)).gxTpr_State)+")", 0);
            AV35i = (short)(AV35i+1);
         }
         AV47emulatorDevice = "";
         if ( ( StringUtil.StrCmp(AV15networkType, "RegTest") == 0 ) && ! String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV46rubyEmulator))) )
         {
            AV47emulatorDevice = "tcp:" + StringUtil.Trim( AV46rubyEmulator);
            cmbavRubydevice.addItem(AV47emulatorDevice, "Ruby emulator ("+AV47emulatorDevice+")", 0);
         }
         if ( AV39rubyResult.gxTpr_Devices.Count == 0 )
         {
            AV37rubyDevice = AV47emulatorDevice;
            AssignAttri("", false, "AV37rubyDevice", AV37rubyDevice);
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV47emulatorDevice)) )
            {
               this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"warning",(string)"No Ruby found on USB",(string)"Connect Ruby and press Find Ruby"}, true);
            }
            else
            {
               this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"warning",(string)"No Ruby found on USB",(string)"Connect Ruby and press Find Ruby, or use the emulator"}, true);
            }
         }
         else
         {
            AV37rubyDevice = StringUtil.Trim( ((GeneXus.Programs.wallet.SdtRubyResult_devicesItem)AV39rubyResult.gxTpr_Devices.Item(1)).gxTpr_Device);
            AssignAttri("", false, "AV37rubyDevice", AV37rubyDevice);
         }
      }

      protected void E200K2( )
      {
         /* Mnemonicnumberwords_Controlvaluechanged Routine */
         returnInSub = false;
         GXt_char1 = AV7error;
         new GeneXus.Programs.wallet.newmnemonic(context ).execute(  AV15networkType,  AV13mnemonicNumberWords,  AV12mnemonicLanguage, out  AV14MnemonicText, out  GXt_char1) ;
         AssignAttri("", false, "AV14MnemonicText", AV14MnemonicText);
         AV7error = GXt_char1;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV7error)) )
         {
            lblTxt1_Visible = 1;
            AssignProp("", false, lblTxt1_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblTxt1_Visible), 5, 0), true);
            bttCreatewallet_Visible = 1;
            AssignProp("", false, bttCreatewallet_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttCreatewallet_Visible), 5, 0), true);
            lblTxt1_Caption = "Please save these"+StringUtil.Str( (decimal)(AV13mnemonicNumberWords), 4, 0)+" words on paper (order is important). This seed will allow you to recover your wallet in case of computer failure.<br>"+"<b>WARNING:</b><br>"+"<ul type=\"circle\">"+"<li>Never disclose your seed.</li>"+"<li>Never type it on a website.</li>"+"<li>Do not store it electronically.</li>"+"<li>The password is part of your \"seed\" and you need it in order to recover the wallet.</li>"+"</ul>";
            AssignProp("", false, lblTxt1_Internalname, "Caption", lblTxt1_Caption, true);
         }
         else
         {
            GX_msglist.addItem(AV7error);
         }
         /*  Sending Event outputs  */
      }

      protected void E210K2( )
      {
         /* 'Create Wallet' Routine */
         returnInSub = false;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV20walletName)) )
         {
            GX_msglist.addItem("The Wallet Name is mandatory");
         }
         else
         {
            if ( GxRegex.IsMatch(AV20walletName,"[~#&@*\\\\[\\]{}/:?\\“+%]+") )
            {
               GX_msglist.addItem("The following characters are not allowed on the name: ~#&@*\\\\[\\]{}/:?\\“+%");
            }
            else
            {
               if ( GxRegex.IsMatch(AV20walletName,"^[ ]") )
               {
                  GX_msglist.addItem("Spaces at the beginning of the name are not allowed");
               }
               else
               {
                  if ( ! ( StringUtil.StrCmp(AV16newPass, AV17newPassConfirm) == 0 ) )
                  {
                     GX_msglist.addItem("The password and password confirm are different, please make sure they are the same");
                  }
                  else
                  {
                     if ( ( StringUtil.StrCmp(AV36keyStorage, "Ruby") == 0 ) || ( StringUtil.StrCmp(AV36keyStorage, "Trezor") == 0 ) || ( StringUtil.StrCmp(AV36keyStorage, "Jade") == 0 ) )
                     {
                        if ( StringUtil.StrCmp(AV36keyStorage, "Ruby") == 0 )
                        {
                           /* Execute user subroutine: 'CREATE RUBY WALLET' */
                           S172 ();
                           if (returnInSub) return;
                        }
                        if ( StringUtil.StrCmp(AV36keyStorage, "Trezor") == 0 )
                        {
                           /* Execute user subroutine: 'CREATE TREZOR WALLET' */
                           S182 ();
                           if (returnInSub) return;
                        }
                        if ( StringUtil.StrCmp(AV36keyStorage, "Jade") == 0 )
                        {
                           /* Execute user subroutine: 'CREATE JADE WALLET' */
                           S192 ();
                           if (returnInSub) return;
                        }
                        if ( AV34created )
                        {
                           context.setWebReturnParms(new Object[] {});
                           context.setWebReturnParmsMetadata(new Object[] {});
                           context.wjLocDisableFrm = 1;
                           context.nUserReturn = 1;
                           returnInSub = true;
                           if (true) return;
                        }
                     }
                     else
                     {
                        if ( (0==AV12mnemonicLanguage) )
                        {
                           GX_msglist.addItem("Please select your Language");
                        }
                        else
                        {
                           if ( (0==AV13mnemonicNumberWords) || String.IsNullOrEmpty(StringUtil.RTrim( AV14MnemonicText)) )
                           {
                              GX_msglist.addItem("Please select number of Words for your Mnemonic");
                           }
                           else
                           {
                              AV33authenticatorBase32 = "";
                              if ( AV23authenticator )
                              {
                                 AV33authenticatorBase32 = StringUtil.Trim( AV27base32String);
                              }
                              GXt_char1 = AV7error;
                              new GeneXus.Programs.wallet.createwalletfrommnemonic(context ).execute(  AV20walletName,  AV15networkType,  AV14MnemonicText,  AV12mnemonicLanguage,  AV16newPass,  AV33authenticatorBase32, out  GXt_char1) ;
                              AV7error = GXt_char1;
                              if ( String.IsNullOrEmpty(StringUtil.RTrim( AV7error)) )
                              {
                                 context.setWebReturnParms(new Object[] {});
                                 context.setWebReturnParmsMetadata(new Object[] {});
                                 context.wjLocDisableFrm = 1;
                                 context.nUserReturn = 1;
                                 returnInSub = true;
                                 if (true) return;
                              }
                              else
                              {
                                 GX_msglist.addItem(AV7error);
                              }
                           }
                        }
                     }
                  }
               }
            }
         }
         /*  Sending Event outputs  */
      }

      protected void S172( )
      {
         /* 'CREATE RUBY WALLET' Routine */
         returnInSub = false;
         AV34created = false;
         AssignAttri("", false, "AV34created", AV34created);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV16newPass)) )
         {
            GX_msglist.addItem("The password is mandatory for a Ruby wallet: it protects the wallet file and the oracle of your PIN");
         }
         else
         {
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV37rubyDevice)) )
            {
               GX_msglist.addItem("Please choose the Ruby device (press Find Ruby)");
            }
            else
            {
               AV33authenticatorBase32 = "";
               if ( AV23authenticator )
               {
                  AV33authenticatorBase32 = StringUtil.Trim( AV27base32String);
               }
               GXt_char1 = AV7error;
               new GeneXus.Programs.wallet.createrubywallet(context ).execute(  AV20walletName,  AV15networkType,  AV37rubyDevice,  AV16newPass,  AV33authenticatorBase32, out  GXt_char1) ;
               AV7error = GXt_char1;
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV7error)) )
               {
                  AV34created = true;
                  AssignAttri("", false, "AV34created", AV34created);
               }
               else
               {
                  GX_msglist.addItem(AV7error);
               }
            }
         }
      }

      protected void S182( )
      {
         /* 'CREATE TREZOR WALLET' Routine */
         returnInSub = false;
         AV34created = false;
         AssignAttri("", false, "AV34created", AV34created);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV16newPass)) )
         {
            GX_msglist.addItem("The password is mandatory for a Trezor wallet: it protects the wallet file");
         }
         else
         {
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV40trezorDevice)) )
            {
               GX_msglist.addItem("Please choose the Trezor (press Find Trezor)");
            }
            else
            {
               AV33authenticatorBase32 = "";
               if ( AV23authenticator )
               {
                  AV33authenticatorBase32 = StringUtil.Trim( AV27base32String);
               }
               GXt_char1 = AV7error;
               new GeneXus.Programs.wallet.createtrezorwallet(context ).execute(  AV20walletName,  AV15networkType,  AV43trezorWalletType,  AV40trezorDevice,  AV16newPass,  AV33authenticatorBase32, out  GXt_char1) ;
               AV7error = GXt_char1;
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV7error)) )
               {
                  AV34created = true;
                  AssignAttri("", false, "AV34created", AV34created);
               }
               else
               {
                  GX_msglist.addItem(AV7error);
               }
            }
         }
      }

      protected void S192( )
      {
         /* 'CREATE JADE WALLET' Routine */
         returnInSub = false;
         AV34created = false;
         AssignAttri("", false, "AV34created", AV34created);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV16newPass)) )
         {
            GX_msglist.addItem("The password is mandatory for a Jade wallet: it protects the wallet file, its utility keys and its oracle");
         }
         else
         {
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV50jadeDevice)) )
            {
               GX_msglist.addItem("Please choose the Jade (press Find Jade)");
            }
            else
            {
               AV33authenticatorBase32 = "";
               if ( AV23authenticator )
               {
                  AV33authenticatorBase32 = StringUtil.Trim( AV27base32String);
               }
               GXt_char1 = AV7error;
               new GeneXus.Programs.wallet.createjadewallet(context ).execute(  AV20walletName,  AV15networkType,  AV56jadeWalletType,  AV50jadeDevice,  AV53jadeOracleMode,  AV16newPass,  AV33authenticatorBase32, out  GXt_char1) ;
               AV7error = GXt_char1;
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV7error)) )
               {
                  AV34created = true;
                  AssignAttri("", false, "AV34created", AV34created);
               }
               else
               {
                  GX_msglist.addItem(AV7error);
               }
            }
         }
      }

      protected void E220K2( )
      {
         /* 'Cancel and close' Routine */
         returnInSub = false;
         context.setWebReturnParms(new Object[] {});
         context.setWebReturnParmsMetadata(new Object[] {});
         context.wjLocDisableFrm = 1;
         context.nUserReturn = 1;
         returnInSub = true;
         if (true) return;
      }

      protected void E230K2( )
      {
         /* Authenticator_Controlvaluechanged Routine */
         returnInSub = false;
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV20walletName)) && ! String.IsNullOrEmpty(StringUtil.RTrim( AV16newPass)) )
         {
            if ( AV23authenticator )
            {
               GXt_char1 = AV7error;
               new GeneXus.Programs.nbitcoin.createrandomkey(context ).execute( out  AV11keyInfo, out  GXt_char1) ;
               AV7error = GXt_char1;
               GXt_char1 = AV7error;
               new GeneXus.Programs.nbitcoin.hextobase32(context ).execute(  StringUtil.Trim( AV11keyInfo.gxTpr_Privatekey), out  AV27base32String, out  GXt_char1) ;
               AssignAttri("", false, "AV27base32String", AV27base32String);
               AV7error = GXt_char1;
               AV25SetupCode = AV26TwoFactorAuthenticator.generatesetupcode("Distributed Cryptography", AV20walletName, StringUtil.Trim( AV27base32String), true, 3);
               AV24qrcode = AV25SetupCode.gxTpr_Qrcodesetupimageurl;
               AssignProp("", false, imgavQrcode_Internalname, "Bitmap", (String.IsNullOrEmpty(StringUtil.RTrim( AV24qrcode)) ? AV57Qrcode_GXI : context.convertURL( context.PathToRelativeUrl( AV24qrcode))), true);
               AssignProp("", false, imgavQrcode_Internalname, "SrcSet", context.GetImageSrcSet( AV24qrcode), true);
               AV57Qrcode_GXI = GXDbFile.PathToUrl( AV25SetupCode.gxTpr_Qrcodesetupimageurl, context);
               AssignProp("", false, imgavQrcode_Internalname, "Bitmap", (String.IsNullOrEmpty(StringUtil.RTrim( AV24qrcode)) ? AV57Qrcode_GXI : context.convertURL( context.PathToRelativeUrl( AV24qrcode))), true);
               AssignProp("", false, imgavQrcode_Internalname, "SrcSet", context.GetImageSrcSet( AV24qrcode), true);
               imgavQrcode_Visible = 1;
               AssignProp("", false, imgavQrcode_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(imgavQrcode_Visible), 5, 0), true);
               chkavShowauthenticatorcode.Visible = 1;
               AssignProp("", false, chkavShowauthenticatorcode_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(chkavShowauthenticatorcode.Visible), 5, 0), true);
            }
            else
            {
               imgavQrcode_Visible = 0;
               AssignProp("", false, imgavQrcode_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(imgavQrcode_Visible), 5, 0), true);
               chkavShowauthenticatorcode.Visible = 0;
               AssignProp("", false, chkavShowauthenticatorcode_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(chkavShowauthenticatorcode.Visible), 5, 0), true);
               AV28showAuthenticatorCode = false;
               AssignAttri("", false, "AV28showAuthenticatorCode", AV28showAuthenticatorCode);
               edtavBase32string_Visible = 0;
               AssignProp("", false, edtavBase32string_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavBase32string_Visible), 5, 0), true);
            }
         }
         else
         {
            AV23authenticator = false;
            AssignAttri("", false, "AV23authenticator", AV23authenticator);
         }
         /*  Sending Event outputs  */
      }

      protected void nextLoad( )
      {
      }

      protected void E240K2( )
      {
         /* Load Routine */
         returnInSub = false;
      }

      public override void setparameters( Object[] obj )
      {
         createObjects();
         initialize();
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
         PA0K2( ) ;
         WS0K2( ) ;
         WE0K2( ) ;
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
            context.AddJavascriptSource(StringUtil.RTrim( ((string)Form.Jscriptsrc.Item(idxLst))), "?2026121517242868", true, true, false);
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
         context.AddJavascriptSource("wallet/createwallet.js", "?2026121517242870", false, true, false);
         /* End function include_jscripts */
      }

      protected void init_web_controls( )
      {
         cmbavNetworktype.Name = "vNETWORKTYPE";
         cmbavNetworktype.WebTags = "";
         cmbavNetworktype.addItem("MainNet", "MainNet", 0);
         cmbavNetworktype.addItem("TestNet", "TestNet (for testing only)", 0);
         cmbavNetworktype.addItem("RegTest", "RegTest (for testing only)", 0);
         if ( cmbavNetworktype.ItemCount > 0 )
         {
            AV15networkType = cmbavNetworktype.getValidValue(AV15networkType);
            AssignAttri("", false, "AV15networkType", AV15networkType);
         }
         radavKeystorage.Name = "vKEYSTORAGE";
         radavKeystorage.WebTags = "";
         radavKeystorage.addItem("Software", "Software (the password protects the keys)", 0);
         radavKeystorage.addItem("Ruby", "Ruby hardware key", 0);
         radavKeystorage.addItem("Trezor", "Trezor hardware wallet", 0);
         radavKeystorage.addItem("Jade", "Jade hardware wallet (Blockstream)", 0);
         cmbavRubydevice.Name = "vRUBYDEVICE";
         cmbavRubydevice.WebTags = "";
         if ( cmbavRubydevice.ItemCount > 0 )
         {
            AV37rubyDevice = cmbavRubydevice.getValidValue(AV37rubyDevice);
            AssignAttri("", false, "AV37rubyDevice", AV37rubyDevice);
         }
         cmbavTrezordevice.Name = "vTREZORDEVICE";
         cmbavTrezordevice.WebTags = "";
         if ( cmbavTrezordevice.ItemCount > 0 )
         {
            AV40trezorDevice = cmbavTrezordevice.getValidValue(AV40trezorDevice);
            AssignAttri("", false, "AV40trezorDevice", AV40trezorDevice);
         }
         cmbavTrezorwallettype.Name = "vTREZORWALLETTYPE";
         cmbavTrezorwallettype.WebTags = "";
         cmbavTrezorwallettype.addItem("SelectWalletType", "Select Wallet Type", 0);
         cmbavTrezorwallettype.addItem("ImportedWIF", "Imported WIF", 0);
         cmbavTrezorwallettype.addItem("BrainWallet", "Brain Wallet", 0);
         cmbavTrezorwallettype.addItem("BIP44", "BIP44 (Legacy)", 0);
         cmbavTrezorwallettype.addItem("BIP49", "BIP49 (SegwitP2SH)", 0);
         cmbavTrezorwallettype.addItem("BIP84", "BIP84 (native Segwit)", 0);
         cmbavTrezorwallettype.addItem("BIP86", "BIP86 (Taproot, deprecated)", 0);
         if ( cmbavTrezorwallettype.ItemCount > 0 )
         {
            AV43trezorWalletType = cmbavTrezorwallettype.getValidValue(AV43trezorWalletType);
            AssignAttri("", false, "AV43trezorWalletType", AV43trezorWalletType);
         }
         cmbavJadedevice.Name = "vJADEDEVICE";
         cmbavJadedevice.WebTags = "";
         if ( cmbavJadedevice.ItemCount > 0 )
         {
            AV50jadeDevice = cmbavJadedevice.getValidValue(AV50jadeDevice);
            AssignAttri("", false, "AV50jadeDevice", AV50jadeDevice);
         }
         cmbavJadewallettype.Name = "vJADEWALLETTYPE";
         cmbavJadewallettype.WebTags = "";
         cmbavJadewallettype.addItem("SelectWalletType", "Select Wallet Type", 0);
         cmbavJadewallettype.addItem("ImportedWIF", "Imported WIF", 0);
         cmbavJadewallettype.addItem("BrainWallet", "Brain Wallet", 0);
         cmbavJadewallettype.addItem("BIP44", "BIP44 (Legacy)", 0);
         cmbavJadewallettype.addItem("BIP49", "BIP49 (SegwitP2SH)", 0);
         cmbavJadewallettype.addItem("BIP84", "BIP84 (native Segwit)", 0);
         cmbavJadewallettype.addItem("BIP86", "BIP86 (Taproot, deprecated)", 0);
         if ( cmbavJadewallettype.ItemCount > 0 )
         {
            AV56jadeWalletType = cmbavJadewallettype.getValidValue(AV56jadeWalletType);
            AssignAttri("", false, "AV56jadeWalletType", AV56jadeWalletType);
         }
         cmbavJadeoraclemode.Name = "vJADEORACLEMODE";
         cmbavJadeoraclemode.WebTags = "";
         if ( cmbavJadeoraclemode.ItemCount > 0 )
         {
            AV53jadeOracleMode = cmbavJadeoraclemode.getValidValue(AV53jadeOracleMode);
            AssignAttri("", false, "AV53jadeOracleMode", AV53jadeOracleMode);
         }
         chkavAuthenticator.Name = "vAUTHENTICATOR";
         chkavAuthenticator.WebTags = "";
         chkavAuthenticator.Caption = "Use 2FA (authenticator) for extra security";
         AssignProp("", false, chkavAuthenticator_Internalname, "TitleCaption", chkavAuthenticator.Caption, true);
         chkavAuthenticator.CheckedValue = "false";
         AV23authenticator = StringUtil.StrToBool( StringUtil.BoolToStr( AV23authenticator));
         AssignAttri("", false, "AV23authenticator", AV23authenticator);
         chkavShowauthenticatorcode.Name = "vSHOWAUTHENTICATORCODE";
         chkavShowauthenticatorcode.WebTags = "";
         chkavShowauthenticatorcode.Caption = "Show Authenticator Code";
         AssignProp("", false, chkavShowauthenticatorcode_Internalname, "TitleCaption", chkavShowauthenticatorcode.Caption, true);
         chkavShowauthenticatorcode.CheckedValue = "false";
         AV28showAuthenticatorCode = StringUtil.StrToBool( StringUtil.BoolToStr( AV28showAuthenticatorCode));
         AssignAttri("", false, "AV28showAuthenticatorCode", AV28showAuthenticatorCode);
         cmbavMnemoniclanguage.Name = "vMNEMONICLANGUAGE";
         cmbavMnemoniclanguage.WebTags = "";
         cmbavMnemoniclanguage.addItem(StringUtil.Trim( StringUtil.Str( (decimal)(0), 4, 0)), "(None)", 0);
         cmbavMnemoniclanguage.addItem("10", "English", 0);
         cmbavMnemoniclanguage.addItem("20", "Spanish", 0);
         if ( cmbavMnemoniclanguage.ItemCount > 0 )
         {
            AV12mnemonicLanguage = (short)(Math.Round(NumberUtil.Val( cmbavMnemoniclanguage.getValidValue(StringUtil.Trim( StringUtil.Str( (decimal)(AV12mnemonicLanguage), 4, 0))), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "AV12mnemonicLanguage", StringUtil.LTrimStr( (decimal)(AV12mnemonicLanguage), 4, 0));
         }
         cmbavMnemonicnumberwords.Name = "vMNEMONICNUMBERWORDS";
         cmbavMnemonicnumberwords.WebTags = "";
         cmbavMnemonicnumberwords.addItem(StringUtil.Trim( StringUtil.Str( (decimal)(0), 4, 0)), "(None)", 0);
         cmbavMnemonicnumberwords.addItem("12", "12", 0);
         cmbavMnemonicnumberwords.addItem("15", "15", 0);
         cmbavMnemonicnumberwords.addItem("18", "18", 0);
         cmbavMnemonicnumberwords.addItem("21", "21", 0);
         cmbavMnemonicnumberwords.addItem("24", "24", 0);
         if ( cmbavMnemonicnumberwords.ItemCount > 0 )
         {
            AV13mnemonicNumberWords = (short)(Math.Round(NumberUtil.Val( cmbavMnemonicnumberwords.getValidValue(StringUtil.Trim( StringUtil.Str( (decimal)(AV13mnemonicNumberWords), 4, 0))), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "AV13mnemonicNumberWords", StringUtil.LTrimStr( (decimal)(AV13mnemonicNumberWords), 4, 0));
         }
         /* End function init_web_controls */
      }

      protected void init_default_properties( )
      {
         edtavWalletname_Internalname = "vWALLETNAME";
         cmbavNetworktype_Internalname = "vNETWORKTYPE";
         radavKeystorage_Internalname = "vKEYSTORAGE";
         cmbavRubydevice_Internalname = "vRUBYDEVICE";
         bttFindruby_Internalname = "FINDRUBY";
         edtavRubyemulator_Internalname = "vRUBYEMULATOR";
         lblRubyhelp_Internalname = "RUBYHELP";
         cmbavTrezordevice_Internalname = "vTREZORDEVICE";
         bttFindtrezor_Internalname = "FINDTREZOR";
         edtavTrezoremulator_Internalname = "vTREZOREMULATOR";
         cmbavTrezorwallettype_Internalname = "vTREZORWALLETTYPE";
         lblTrezorhelp_Internalname = "TREZORHELP";
         cmbavJadedevice_Internalname = "vJADEDEVICE";
         bttFindjade_Internalname = "FINDJADE";
         edtavJadeemulator_Internalname = "vJADEEMULATOR";
         cmbavJadewallettype_Internalname = "vJADEWALLETTYPE";
         cmbavJadeoraclemode_Internalname = "vJADEORACLEMODE";
         lblJadeoraclewarning_Internalname = "JADEORACLEWARNING";
         lblJadehelp_Internalname = "JADEHELP";
         edtavNewpass_Internalname = "vNEWPASS";
         edtavNewpassconfirm_Internalname = "vNEWPASSCONFIRM";
         chkavAuthenticator_Internalname = "vAUTHENTICATOR";
         imgavQrcode_Internalname = "vQRCODE";
         chkavShowauthenticatorcode_Internalname = "vSHOWAUTHENTICATORCODE";
         edtavBase32string_Internalname = "vBASE32STRING";
         cmbavMnemoniclanguage_Internalname = "vMNEMONICLANGUAGE";
         cmbavMnemonicnumberwords_Internalname = "vMNEMONICNUMBERWORDS";
         edtavMnemonictext_Internalname = "vMNEMONICTEXT";
         lblTxt1_Internalname = "TXT1";
         bttCreatewallet_Internalname = "CREATEWALLET";
         bttCancel_Internalname = "CANCEL";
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
         chkavShowauthenticatorcode.Caption = "Show Authenticator Code";
         chkavAuthenticator.Caption = "Use 2FA (authenticator) for extra security";
         bttCreatewallet_Visible = 1;
         lblTxt1_Caption = "This seed will allow you to recover your wallet in case of computer failure.";
         lblTxt1_Visible = 1;
         edtavMnemonictext_Enabled = 1;
         edtavMnemonictext_Visible = 1;
         cmbavMnemonicnumberwords_Jsonclick = "";
         cmbavMnemonicnumberwords.Enabled = 1;
         cmbavMnemonicnumberwords.Visible = 1;
         cmbavMnemoniclanguage_Jsonclick = "";
         cmbavMnemoniclanguage.Enabled = 1;
         cmbavMnemoniclanguage.Visible = 1;
         edtavBase32string_Jsonclick = "";
         edtavBase32string_Enabled = 1;
         edtavBase32string_Visible = 1;
         chkavShowauthenticatorcode.Enabled = 1;
         chkavShowauthenticatorcode.Visible = 1;
         imgavQrcode_gximage = "";
         imgavQrcode_Visible = 1;
         chkavAuthenticator.Enabled = 1;
         edtavNewpassconfirm_Jsonclick = "";
         edtavNewpassconfirm_Enabled = 1;
         edtavNewpass_Jsonclick = "";
         edtavNewpass_Enabled = 1;
         lblJadehelp_Visible = 1;
         lblJadeoraclewarning_Visible = 1;
         cmbavJadeoraclemode_Jsonclick = "";
         cmbavJadeoraclemode.Enabled = 1;
         cmbavJadeoraclemode.Visible = 1;
         cmbavJadewallettype_Jsonclick = "";
         cmbavJadewallettype.Enabled = 1;
         cmbavJadewallettype.Visible = 1;
         edtavJadeemulator_Jsonclick = "";
         edtavJadeemulator_Enabled = 1;
         edtavJadeemulator_Visible = 1;
         bttFindjade_Visible = 1;
         cmbavJadedevice_Jsonclick = "";
         cmbavJadedevice.Enabled = 1;
         cmbavJadedevice.Visible = 1;
         lblTrezorhelp_Visible = 1;
         cmbavTrezorwallettype_Jsonclick = "";
         cmbavTrezorwallettype.Enabled = 1;
         cmbavTrezorwallettype.Visible = 1;
         edtavTrezoremulator_Jsonclick = "";
         edtavTrezoremulator_Enabled = 1;
         edtavTrezoremulator_Visible = 1;
         bttFindtrezor_Visible = 1;
         cmbavTrezordevice_Jsonclick = "";
         cmbavTrezordevice.Enabled = 1;
         cmbavTrezordevice.Visible = 1;
         lblRubyhelp_Visible = 1;
         edtavRubyemulator_Jsonclick = "";
         edtavRubyemulator_Enabled = 1;
         edtavRubyemulator_Visible = 1;
         bttFindruby_Visible = 1;
         cmbavRubydevice_Jsonclick = "";
         cmbavRubydevice.Enabled = 1;
         cmbavRubydevice.Visible = 1;
         radavKeystorage_Jsonclick = "";
         cmbavNetworktype_Jsonclick = "";
         cmbavNetworktype.Enabled = 1;
         edtavWalletname_Enabled = 1;
         Form.Headerrawhtml = "";
         Form.Background = "";
         Form.Textcolor = 0;
         Form.Backcolor = (int)(0xFFFFFF);
         Form.Caption = "Create Wallet";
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
         setEventMetadata("REFRESH","""{"handler":"Refresh","iparms":[{"av":"radavKeystorage"},{"av":"AV36keyStorage","fld":"vKEYSTORAGE","type":"char"},{"av":"AV23authenticator","fld":"vAUTHENTICATOR","type":"boolean"},{"av":"AV28showAuthenticatorCode","fld":"vSHOWAUTHENTICATORCODE","type":"boolean"}]}""");
         setEventMetadata("VNETWORKTYPE.CONTROLVALUECHANGED","""{"handler":"E120K2","iparms":[{"av":"radavKeystorage"},{"av":"AV36keyStorage","fld":"vKEYSTORAGE","type":"char"},{"av":"cmbavNetworktype"},{"av":"AV15networkType","fld":"vNETWORKTYPE","type":"char"},{"av":"cmbavJadeoraclemode"},{"av":"AV53jadeOracleMode","fld":"vJADEORACLEMODE","type":"char"},{"av":"AV14MnemonicText","fld":"vMNEMONICTEXT","type":"vchar"},{"av":"AV46rubyEmulator","fld":"vRUBYEMULATOR","type":"svchar"},{"av":"AV44trezorEmulator","fld":"vTREZOREMULATOR","type":"svchar"},{"av":"AV48firstDevice","fld":"vFIRSTDEVICE","type":"svchar"},{"av":"AV51jadeEmulator","fld":"vJADEEMULATOR","type":"svchar"}]""");
         setEventMetadata("VNETWORKTYPE.CONTROLVALUECHANGED",""","oparms":[{"av":"edtavRubyemulator_Visible","ctrl":"vRUBYEMULATOR","prop":"Visible"},{"av":"edtavTrezoremulator_Visible","ctrl":"vTREZOREMULATOR","prop":"Visible"},{"av":"cmbavTrezordevice"},{"av":"cmbavTrezorwallettype"},{"ctrl":"FINDTREZOR","prop":"Visible"},{"av":"lblTrezorhelp_Visible","ctrl":"TREZORHELP","prop":"Visible"},{"av":"edtavJadeemulator_Visible","ctrl":"vJADEEMULATOR","prop":"Visible"},{"av":"cmbavJadedevice"},{"av":"cmbavJadewallettype"},{"av":"cmbavJadeoraclemode"},{"ctrl":"FINDJADE","prop":"Visible"},{"av":"lblJadehelp_Visible","ctrl":"JADEHELP","prop":"Visible"},{"av":"lblJadeoraclewarning_Visible","ctrl":"JADEORACLEWARNING","prop":"Visible"},{"av":"cmbavMnemoniclanguage"},{"av":"cmbavMnemonicnumberwords"},{"av":"edtavMnemonictext_Visible","ctrl":"vMNEMONICTEXT","prop":"Visible"},{"av":"lblTxt1_Visible","ctrl":"TXT1","prop":"Visible"},{"av":"cmbavRubydevice"},{"ctrl":"FINDRUBY","prop":"Visible"},{"av":"lblRubyhelp_Visible","ctrl":"RUBYHELP","prop":"Visible"},{"ctrl":"CREATEWALLET","prop":"Visible"},{"av":"AV37rubyDevice","fld":"vRUBYDEVICE","type":"svchar"},{"av":"AV40trezorDevice","fld":"vTREZORDEVICE","type":"svchar"},{"av":"AV48firstDevice","fld":"vFIRSTDEVICE","type":"svchar"},{"av":"AV50jadeDevice","fld":"vJADEDEVICE","type":"svchar"}]}""");
         setEventMetadata("VRUBYEMULATOR.CONTROLVALUECHANGED","""{"handler":"E130K2","iparms":[{"av":"cmbavNetworktype"},{"av":"AV15networkType","fld":"vNETWORKTYPE","type":"char"},{"av":"AV46rubyEmulator","fld":"vRUBYEMULATOR","type":"svchar"}]""");
         setEventMetadata("VRUBYEMULATOR.CONTROLVALUECHANGED",""","oparms":[{"av":"cmbavRubydevice"},{"av":"AV37rubyDevice","fld":"vRUBYDEVICE","type":"svchar"}]}""");
         setEventMetadata("VTREZOREMULATOR.CONTROLVALUECHANGED","""{"handler":"E140K2","iparms":[{"av":"cmbavNetworktype"},{"av":"AV15networkType","fld":"vNETWORKTYPE","type":"char"},{"av":"AV44trezorEmulator","fld":"vTREZOREMULATOR","type":"svchar"},{"av":"AV48firstDevice","fld":"vFIRSTDEVICE","type":"svchar"}]""");
         setEventMetadata("VTREZOREMULATOR.CONTROLVALUECHANGED",""","oparms":[{"av":"cmbavTrezordevice"},{"av":"AV40trezorDevice","fld":"vTREZORDEVICE","type":"svchar"},{"av":"AV48firstDevice","fld":"vFIRSTDEVICE","type":"svchar"}]}""");
         setEventMetadata("VJADEEMULATOR.CONTROLVALUECHANGED","""{"handler":"E150K2","iparms":[{"av":"cmbavNetworktype"},{"av":"AV15networkType","fld":"vNETWORKTYPE","type":"char"},{"av":"AV51jadeEmulator","fld":"vJADEEMULATOR","type":"svchar"},{"av":"AV48firstDevice","fld":"vFIRSTDEVICE","type":"svchar"}]""");
         setEventMetadata("VJADEEMULATOR.CONTROLVALUECHANGED",""","oparms":[{"av":"cmbavJadedevice"},{"av":"AV50jadeDevice","fld":"vJADEDEVICE","type":"svchar"},{"av":"AV48firstDevice","fld":"vFIRSTDEVICE","type":"svchar"}]}""");
         setEventMetadata("VKEYSTORAGE.CONTROLVALUECHANGED","""{"handler":"E160K2","iparms":[{"av":"radavKeystorage"},{"av":"AV36keyStorage","fld":"vKEYSTORAGE","type":"char"},{"av":"cmbavNetworktype"},{"av":"AV15networkType","fld":"vNETWORKTYPE","type":"char"},{"av":"cmbavJadeoraclemode"},{"av":"AV53jadeOracleMode","fld":"vJADEORACLEMODE","type":"char"},{"av":"AV14MnemonicText","fld":"vMNEMONICTEXT","type":"vchar"},{"av":"AV46rubyEmulator","fld":"vRUBYEMULATOR","type":"svchar"},{"av":"AV44trezorEmulator","fld":"vTREZOREMULATOR","type":"svchar"},{"av":"AV48firstDevice","fld":"vFIRSTDEVICE","type":"svchar"},{"av":"AV51jadeEmulator","fld":"vJADEEMULATOR","type":"svchar"}]""");
         setEventMetadata("VKEYSTORAGE.CONTROLVALUECHANGED",""","oparms":[{"av":"edtavRubyemulator_Visible","ctrl":"vRUBYEMULATOR","prop":"Visible"},{"av":"edtavTrezoremulator_Visible","ctrl":"vTREZOREMULATOR","prop":"Visible"},{"av":"cmbavTrezordevice"},{"av":"cmbavTrezorwallettype"},{"ctrl":"FINDTREZOR","prop":"Visible"},{"av":"lblTrezorhelp_Visible","ctrl":"TREZORHELP","prop":"Visible"},{"av":"edtavJadeemulator_Visible","ctrl":"vJADEEMULATOR","prop":"Visible"},{"av":"cmbavJadedevice"},{"av":"cmbavJadewallettype"},{"av":"cmbavJadeoraclemode"},{"ctrl":"FINDJADE","prop":"Visible"},{"av":"lblJadehelp_Visible","ctrl":"JADEHELP","prop":"Visible"},{"av":"lblJadeoraclewarning_Visible","ctrl":"JADEORACLEWARNING","prop":"Visible"},{"av":"cmbavMnemoniclanguage"},{"av":"cmbavMnemonicnumberwords"},{"av":"edtavMnemonictext_Visible","ctrl":"vMNEMONICTEXT","prop":"Visible"},{"av":"lblTxt1_Visible","ctrl":"TXT1","prop":"Visible"},{"av":"cmbavRubydevice"},{"ctrl":"FINDRUBY","prop":"Visible"},{"av":"lblRubyhelp_Visible","ctrl":"RUBYHELP","prop":"Visible"},{"ctrl":"CREATEWALLET","prop":"Visible"},{"av":"AV37rubyDevice","fld":"vRUBYDEVICE","type":"svchar"},{"av":"AV43trezorWalletType","fld":"vTREZORWALLETTYPE","type":"char"},{"av":"AV40trezorDevice","fld":"vTREZORDEVICE","type":"svchar"},{"av":"AV48firstDevice","fld":"vFIRSTDEVICE","type":"svchar"},{"av":"AV56jadeWalletType","fld":"vJADEWALLETTYPE","type":"char"},{"av":"AV53jadeOracleMode","fld":"vJADEORACLEMODE","type":"char"},{"av":"AV50jadeDevice","fld":"vJADEDEVICE","type":"svchar"}]}""");
         setEventMetadata("'FIND RUBY'","""{"handler":"E170K2","iparms":[{"av":"cmbavNetworktype"},{"av":"AV15networkType","fld":"vNETWORKTYPE","type":"char"},{"av":"AV46rubyEmulator","fld":"vRUBYEMULATOR","type":"svchar"}]""");
         setEventMetadata("'FIND RUBY'",""","oparms":[{"av":"cmbavRubydevice"},{"av":"AV37rubyDevice","fld":"vRUBYDEVICE","type":"svchar"}]}""");
         setEventMetadata("'FIND TREZOR'","""{"handler":"E180K2","iparms":[{"av":"cmbavNetworktype"},{"av":"AV15networkType","fld":"vNETWORKTYPE","type":"char"},{"av":"AV44trezorEmulator","fld":"vTREZOREMULATOR","type":"svchar"},{"av":"AV48firstDevice","fld":"vFIRSTDEVICE","type":"svchar"}]""");
         setEventMetadata("'FIND TREZOR'",""","oparms":[{"av":"cmbavTrezordevice"},{"av":"AV40trezorDevice","fld":"vTREZORDEVICE","type":"svchar"},{"av":"AV48firstDevice","fld":"vFIRSTDEVICE","type":"svchar"}]}""");
         setEventMetadata("'FIND JADE'","""{"handler":"E190K2","iparms":[{"av":"cmbavNetworktype"},{"av":"AV15networkType","fld":"vNETWORKTYPE","type":"char"},{"av":"AV51jadeEmulator","fld":"vJADEEMULATOR","type":"svchar"},{"av":"AV48firstDevice","fld":"vFIRSTDEVICE","type":"svchar"}]""");
         setEventMetadata("'FIND JADE'",""","oparms":[{"av":"cmbavJadedevice"},{"av":"AV50jadeDevice","fld":"vJADEDEVICE","type":"svchar"},{"av":"AV48firstDevice","fld":"vFIRSTDEVICE","type":"svchar"}]}""");
         setEventMetadata("VMNEMONICNUMBERWORDS.CONTROLVALUECHANGED","""{"handler":"E200K2","iparms":[{"av":"cmbavNetworktype"},{"av":"AV15networkType","fld":"vNETWORKTYPE","type":"char"},{"av":"cmbavMnemonicnumberwords"},{"av":"AV13mnemonicNumberWords","fld":"vMNEMONICNUMBERWORDS","pic":"ZZZ9","type":"int"},{"av":"cmbavMnemoniclanguage"},{"av":"AV12mnemonicLanguage","fld":"vMNEMONICLANGUAGE","pic":"ZZZ9","type":"int"}]""");
         setEventMetadata("VMNEMONICNUMBERWORDS.CONTROLVALUECHANGED",""","oparms":[{"av":"AV14MnemonicText","fld":"vMNEMONICTEXT","type":"vchar"},{"av":"lblTxt1_Visible","ctrl":"TXT1","prop":"Visible"},{"ctrl":"CREATEWALLET","prop":"Visible"},{"av":"lblTxt1_Caption","ctrl":"TXT1","prop":"Caption"}]}""");
         setEventMetadata("'CREATE WALLET'","""{"handler":"E210K2","iparms":[{"av":"AV20walletName","fld":"vWALLETNAME","type":"char"},{"av":"AV16newPass","fld":"vNEWPASS","type":"char"},{"av":"AV17newPassConfirm","fld":"vNEWPASSCONFIRM","type":"char"},{"av":"radavKeystorage"},{"av":"AV36keyStorage","fld":"vKEYSTORAGE","type":"char"},{"av":"AV34created","fld":"vCREATED","type":"boolean"},{"av":"cmbavMnemoniclanguage"},{"av":"AV12mnemonicLanguage","fld":"vMNEMONICLANGUAGE","pic":"ZZZ9","type":"int"},{"av":"cmbavMnemonicnumberwords"},{"av":"AV13mnemonicNumberWords","fld":"vMNEMONICNUMBERWORDS","pic":"ZZZ9","type":"int"},{"av":"AV14MnemonicText","fld":"vMNEMONICTEXT","type":"vchar"},{"av":"AV23authenticator","fld":"vAUTHENTICATOR","type":"boolean"},{"av":"AV27base32String","fld":"vBASE32STRING","type":"char"},{"av":"cmbavNetworktype"},{"av":"AV15networkType","fld":"vNETWORKTYPE","type":"char"},{"av":"cmbavRubydevice"},{"av":"AV37rubyDevice","fld":"vRUBYDEVICE","type":"svchar"},{"av":"cmbavTrezordevice"},{"av":"AV40trezorDevice","fld":"vTREZORDEVICE","type":"svchar"},{"av":"cmbavTrezorwallettype"},{"av":"AV43trezorWalletType","fld":"vTREZORWALLETTYPE","type":"char"},{"av":"cmbavJadedevice"},{"av":"AV50jadeDevice","fld":"vJADEDEVICE","type":"svchar"},{"av":"cmbavJadewallettype"},{"av":"AV56jadeWalletType","fld":"vJADEWALLETTYPE","type":"char"},{"av":"cmbavJadeoraclemode"},{"av":"AV53jadeOracleMode","fld":"vJADEORACLEMODE","type":"char"}]""");
         setEventMetadata("'CREATE WALLET'",""","oparms":[{"av":"AV34created","fld":"vCREATED","type":"boolean"}]}""");
         setEventMetadata("'CANCEL AND CLOSE'","""{"handler":"E220K2","iparms":[]}""");
         setEventMetadata("VAUTHENTICATOR.CONTROLVALUECHANGED","""{"handler":"E230K2","iparms":[{"av":"AV20walletName","fld":"vWALLETNAME","type":"char"},{"av":"AV16newPass","fld":"vNEWPASS","type":"char"},{"av":"AV23authenticator","fld":"vAUTHENTICATOR","type":"boolean"}]""");
         setEventMetadata("VAUTHENTICATOR.CONTROLVALUECHANGED",""","oparms":[{"av":"AV27base32String","fld":"vBASE32STRING","type":"char"},{"av":"AV24qrcode","fld":"vQRCODE","type":"bits"},{"av":"AV28showAuthenticatorCode","fld":"vSHOWAUTHENTICATORCODE","type":"boolean"},{"av":"edtavBase32string_Visible","ctrl":"vBASE32STRING","prop":"Visible"},{"av":"imgavQrcode_Visible","ctrl":"vQRCODE","prop":"Visible"},{"av":"chkavShowauthenticatorcode.Visible","ctrl":"vSHOWAUTHENTICATORCODE","prop":"Visible"},{"av":"AV23authenticator","fld":"vAUTHENTICATOR","type":"boolean"}]}""");
         setEventMetadata("VALIDV_NETWORKTYPE","""{"handler":"Validv_Networktype","iparms":[]}""");
         setEventMetadata("VALIDV_KEYSTORAGE","""{"handler":"Validv_Keystorage","iparms":[]}""");
         setEventMetadata("VALIDV_TREZORWALLETTYPE","""{"handler":"Validv_Trezorwallettype","iparms":[]}""");
         setEventMetadata("VALIDV_JADEWALLETTYPE","""{"handler":"Validv_Jadewallettype","iparms":[]}""");
         setEventMetadata("VALIDV_MNEMONICLANGUAGE","""{"handler":"Validv_Mnemoniclanguage","iparms":[]}""");
         setEventMetadata("VALIDV_MNEMONICNUMBERWORDS","""{"handler":"Validv_Mnemonicnumberwords","iparms":[]}""");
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
         gxfirstwebparm = "";
         gxfirstwebparm_bkp = "";
         sDynURL = "";
         FormProcess = "";
         bodyStyle = "";
         GXKey = "";
         AV48firstDevice = "";
         GX_FocusControl = "";
         Form = new GXWebForm();
         sPrefix = "";
         TempTags = "";
         ClassString = "";
         StyleString = "";
         AV20walletName = "";
         AV15networkType = "";
         AV36keyStorage = "";
         AV37rubyDevice = "";
         bttFindruby_Jsonclick = "";
         AV46rubyEmulator = "";
         lblRubyhelp_Jsonclick = "";
         AV40trezorDevice = "";
         bttFindtrezor_Jsonclick = "";
         AV44trezorEmulator = "";
         AV43trezorWalletType = "";
         lblTrezorhelp_Jsonclick = "";
         AV50jadeDevice = "";
         bttFindjade_Jsonclick = "";
         AV51jadeEmulator = "";
         AV56jadeWalletType = "";
         AV53jadeOracleMode = "";
         lblJadeoraclewarning_Jsonclick = "";
         lblJadehelp_Jsonclick = "";
         AV16newPass = "";
         AV17newPassConfirm = "";
         AV24qrcode = "";
         AV57Qrcode_GXI = "";
         sImgUrl = "";
         AV27base32String = "";
         AV14MnemonicText = "";
         lblTxt1_Jsonclick = "";
         bttCreatewallet_Jsonclick = "";
         bttCancel_Jsonclick = "";
         sEvt = "";
         EvtGridId = "";
         EvtRowId = "";
         sEvtType = "";
         AV55jadeResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV54jadeProcessor = new GeneXus.Programs.distributedcryptographylib.SdtJadeProcessor(context);
         AV52jadeError = "";
         AV42trezorResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV41trezorProcessor = new GeneXus.Programs.distributedcryptographylib.SdtTrezorProcessor(context);
         AV45trezorError = "";
         AV39rubyResult = new GeneXus.Programs.wallet.SdtRubyResult(context);
         AV38rubyProcessor = new GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor(context);
         AV47emulatorDevice = "";
         AV7error = "";
         AV33authenticatorBase32 = "";
         AV11keyInfo = new GeneXus.Programs.nbitcoin.SdtKeyInfo(context);
         GXt_char1 = "";
         AV25SetupCode = new GeneXus.Programs.googleauthenticator.SdtSetupCode(context);
         AV26TwoFactorAuthenticator = new GeneXus.Programs.googleauthenticator.SdtTwoFactorAuthenticator(context);
         BackMsgLst = new msglist();
         LclMsgLst = new msglist();
         /* GeneXus formulas. */
         edtavBase32string_Enabled = 0;
         edtavMnemonictext_Enabled = 0;
      }

      private short nGotPars ;
      private short GxWebError ;
      private short gxajaxcallmode ;
      private short wbEnd ;
      private short wbStart ;
      private short AV12mnemonicLanguage ;
      private short AV13mnemonicNumberWords ;
      private short nDonePA ;
      private short gxcookieaux ;
      private short AV49found ;
      private short AV35i ;
      private short nGXWrapped ;
      private int edtavWalletname_Enabled ;
      private int bttFindruby_Visible ;
      private int edtavRubyemulator_Visible ;
      private int edtavRubyemulator_Enabled ;
      private int lblRubyhelp_Visible ;
      private int bttFindtrezor_Visible ;
      private int edtavTrezoremulator_Visible ;
      private int edtavTrezoremulator_Enabled ;
      private int lblTrezorhelp_Visible ;
      private int bttFindjade_Visible ;
      private int edtavJadeemulator_Visible ;
      private int edtavJadeemulator_Enabled ;
      private int lblJadeoraclewarning_Visible ;
      private int lblJadehelp_Visible ;
      private int edtavNewpass_Enabled ;
      private int edtavNewpassconfirm_Enabled ;
      private int imgavQrcode_Visible ;
      private int edtavBase32string_Visible ;
      private int edtavBase32string_Enabled ;
      private int edtavMnemonictext_Visible ;
      private int edtavMnemonictext_Enabled ;
      private int lblTxt1_Visible ;
      private int bttCreatewallet_Visible ;
      private int idxLst ;
      private string gxfirstwebparm ;
      private string gxfirstwebparm_bkp ;
      private string sDynURL ;
      private string FormProcess ;
      private string bodyStyle ;
      private string GXKey ;
      private string GX_FocusControl ;
      private string sPrefix ;
      private string divMaintable_Internalname ;
      private string edtavWalletname_Internalname ;
      private string TempTags ;
      private string ClassString ;
      private string StyleString ;
      private string AV20walletName ;
      private string cmbavNetworktype_Internalname ;
      private string AV15networkType ;
      private string cmbavNetworktype_Jsonclick ;
      private string radavKeystorage_Internalname ;
      private string AV36keyStorage ;
      private string radavKeystorage_Jsonclick ;
      private string cmbavRubydevice_Internalname ;
      private string cmbavRubydevice_Jsonclick ;
      private string bttFindruby_Internalname ;
      private string bttFindruby_Jsonclick ;
      private string edtavRubyemulator_Internalname ;
      private string edtavRubyemulator_Jsonclick ;
      private string lblRubyhelp_Internalname ;
      private string lblRubyhelp_Jsonclick ;
      private string cmbavTrezordevice_Internalname ;
      private string cmbavTrezordevice_Jsonclick ;
      private string bttFindtrezor_Internalname ;
      private string bttFindtrezor_Jsonclick ;
      private string edtavTrezoremulator_Internalname ;
      private string edtavTrezoremulator_Jsonclick ;
      private string cmbavTrezorwallettype_Internalname ;
      private string AV43trezorWalletType ;
      private string cmbavTrezorwallettype_Jsonclick ;
      private string lblTrezorhelp_Internalname ;
      private string lblTrezorhelp_Jsonclick ;
      private string cmbavJadedevice_Internalname ;
      private string cmbavJadedevice_Jsonclick ;
      private string bttFindjade_Internalname ;
      private string bttFindjade_Jsonclick ;
      private string edtavJadeemulator_Internalname ;
      private string edtavJadeemulator_Jsonclick ;
      private string cmbavJadewallettype_Internalname ;
      private string AV56jadeWalletType ;
      private string cmbavJadewallettype_Jsonclick ;
      private string cmbavJadeoraclemode_Internalname ;
      private string AV53jadeOracleMode ;
      private string cmbavJadeoraclemode_Jsonclick ;
      private string lblJadeoraclewarning_Internalname ;
      private string lblJadeoraclewarning_Jsonclick ;
      private string lblJadehelp_Internalname ;
      private string lblJadehelp_Jsonclick ;
      private string edtavNewpass_Internalname ;
      private string AV16newPass ;
      private string edtavNewpass_Jsonclick ;
      private string edtavNewpassconfirm_Internalname ;
      private string AV17newPassConfirm ;
      private string edtavNewpassconfirm_Jsonclick ;
      private string chkavAuthenticator_Internalname ;
      private string imgavQrcode_Internalname ;
      private string imgavQrcode_gximage ;
      private string sImgUrl ;
      private string chkavShowauthenticatorcode_Internalname ;
      private string edtavBase32string_Internalname ;
      private string AV27base32String ;
      private string edtavBase32string_Jsonclick ;
      private string cmbavMnemoniclanguage_Internalname ;
      private string cmbavMnemoniclanguage_Jsonclick ;
      private string cmbavMnemonicnumberwords_Internalname ;
      private string cmbavMnemonicnumberwords_Jsonclick ;
      private string edtavMnemonictext_Internalname ;
      private string lblTxt1_Internalname ;
      private string lblTxt1_Caption ;
      private string lblTxt1_Jsonclick ;
      private string bttCreatewallet_Internalname ;
      private string bttCreatewallet_Jsonclick ;
      private string bttCancel_Internalname ;
      private string bttCancel_Jsonclick ;
      private string sEvt ;
      private string EvtGridId ;
      private string EvtRowId ;
      private string sEvtType ;
      private string AV33authenticatorBase32 ;
      private string GXt_char1 ;
      private bool entryPointCalled ;
      private bool toggleJsOutput ;
      private bool AV34created ;
      private bool wbLoad ;
      private bool AV23authenticator ;
      private bool AV24qrcode_IsBlob ;
      private bool AV28showAuthenticatorCode ;
      private bool Rfr0gs ;
      private bool wbErr ;
      private bool gxdyncontrolsrefreshing ;
      private bool returnInSub ;
      private string AV14MnemonicText ;
      private string AV48firstDevice ;
      private string AV37rubyDevice ;
      private string AV46rubyEmulator ;
      private string AV40trezorDevice ;
      private string AV44trezorEmulator ;
      private string AV50jadeDevice ;
      private string AV51jadeEmulator ;
      private string AV57Qrcode_GXI ;
      private string AV52jadeError ;
      private string AV45trezorError ;
      private string AV47emulatorDevice ;
      private string AV7error ;
      private string AV24qrcode ;
      private GXWebForm Form ;
      private IGxDataStore dsDefault ;
      private GXCombobox cmbavNetworktype ;
      private GXRadio radavKeystorage ;
      private GXCombobox cmbavRubydevice ;
      private GXCombobox cmbavTrezordevice ;
      private GXCombobox cmbavTrezorwallettype ;
      private GXCombobox cmbavJadedevice ;
      private GXCombobox cmbavJadewallettype ;
      private GXCombobox cmbavJadeoraclemode ;
      private GXCheckbox chkavAuthenticator ;
      private GXCheckbox chkavShowauthenticatorcode ;
      private GXCombobox cmbavMnemoniclanguage ;
      private GXCombobox cmbavMnemonicnumberwords ;
      private GeneXus.Programs.wallet.SdtRubyResult AV55jadeResult ;
      private GeneXus.Programs.distributedcryptographylib.SdtJadeProcessor AV54jadeProcessor ;
      private GeneXus.Programs.wallet.SdtRubyResult AV42trezorResult ;
      private GeneXus.Programs.distributedcryptographylib.SdtTrezorProcessor AV41trezorProcessor ;
      private GeneXus.Programs.wallet.SdtRubyResult AV39rubyResult ;
      private GeneXus.Programs.distributedcryptographylib.SdtRubyProcessor AV38rubyProcessor ;
      private GeneXus.Programs.nbitcoin.SdtKeyInfo AV11keyInfo ;
      private GeneXus.Programs.googleauthenticator.SdtSetupCode AV25SetupCode ;
      private GeneXus.Programs.googleauthenticator.SdtTwoFactorAuthenticator AV26TwoFactorAuthenticator ;
      private msglist BackMsgLst ;
      private msglist LclMsgLst ;
   }

}
