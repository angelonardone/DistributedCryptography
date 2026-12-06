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
namespace GeneXus.Programs.hsm {
   public class hsmconfig : GXDataArea
   {
      public hsmconfig( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public hsmconfig( IGxContext context )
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
         chkavActivate = new GXCheckbox();
         chkavRequirehmac = new GXCheckbox();
         chkavOnruby = new GXCheckbox();
         cmbavFinishgeneration = new GXCombobox();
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
         PA342( ) ;
         gxajaxcallmode = (short)((isAjaxCallMode( ) ? 1 : 0));
         if ( ( gxajaxcallmode == 0 ) && ( GxWebError == 0 ) )
         {
            START342( ) ;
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
         context.AddJavascriptSource("UserControls/Wallet.UC_Clipboard_v1Render.js", "", false, true, false);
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
         context.WriteHtmlTextNl( "<form id=\"MAINFORM\" autocomplete=\"off\" name=\"MAINFORM\" method=\"post\" tabindex=-1  class=\"form-horizontal Form\" data-gx-class=\"form-horizontal Form\" novalidate action=\""+formatLink("hsm.hsmconfig") +"\">") ;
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
         GxWebStd.gx_boolean_hidden_field( context, "vISRUBYWALLET", AV40isRubyWallet);
         GxWebStd.gx_hidden_field( context, "gxhash_vISRUBYWALLET", GetSecureSignedToken( "", AV40isRubyWallet, context));
         GXKey = Decrypt64( context.GetCookie( "GX_SESSION_ID"), Crypto.GetServerKey( ));
      }

      protected void SendCloseFormHiddens( )
      {
         /* Send hidden variables. */
         /* Send saved values. */
         send_integrity_footer_hashes( ) ;
         GxWebStd.gx_boolean_hidden_field( context, "vSAVEDACTIVATE", AV19savedActivate);
         GxWebStd.gx_boolean_hidden_field( context, "vHASAPIKEY", AV17hasApiKey);
         GxWebStd.gx_boolean_hidden_field( context, "vHASUNFINISHED", AV29hasUnfinished);
         GxWebStd.gx_hidden_field( context, "vFINDRESULT", StringUtil.RTrim( AV26findResult));
         GxWebStd.gx_boolean_hidden_field( context, "vCANRESTORE", AV21canRestore);
         GxWebStd.gx_boolean_hidden_field( context, "vISRUBYWALLET", AV40isRubyWallet);
         GxWebStd.gx_hidden_field( context, "gxhash_vISRUBYWALLET", GetSecureSignedToken( "", AV40isRubyWallet, context));
         GxWebStd.gx_boolean_hidden_field( context, "vFINDPENDING", AV24findPending);
         GxWebStd.gx_boolean_hidden_field( context, "vSAVEDREQUIREHMAC", AV20savedRequireHmac);
         GxWebStd.gx_hidden_field( context, "vGENERATION", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV28generation), 7, 0, ".", "")));
         GxWebStd.gx_boolean_hidden_field( context, "vUSERRESPONSE", AV38UserResponse);
         GxWebStd.gx_hidden_field( context, "vPENDINGACTION", StringUtil.RTrim( AV34pendingAction));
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
            WE342( ) ;
            context.WriteHtmlText( "</div>") ;
         }
      }

      public override void DispatchEvents( )
      {
         EVT342( ) ;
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
         return formatLink("hsm.hsmconfig")  ;
      }

      public override string GetPgmname( )
      {
         return "HSM.HSMconfig" ;
      }

      public override string GetPgmdesc( )
      {
         return "HSMconfig" ;
      }

      protected void WB340( )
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
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavHsmderivationpath_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavHsmderivationpath_Internalname, "HSM Derivation Path", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Multiple line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 8,'',false,'',0)\"";
            ClassString = "Attribute";
            StyleString = "";
            ClassString = "Attribute";
            StyleString = "";
            GxWebStd.gx_html_textarea( context, edtavHsmderivationpath_Internalname, StringUtil.RTrim( AV5hsmDerivationPath), "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,8);\"", 0, 1, edtavHsmderivationpath_Enabled, 0, 80, "chr", 4, "row", 0, StyleString, ClassString, "", "", "250", -1, 0, "", "", -1, true, "", "'"+""+"'"+",false,"+"'"+""+"'", 0, "", "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+chkavActivate_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, chkavActivate_Internalname, "Activate", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Check box */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 13,'',false,'',0)\"";
            ClassString = "Attribute";
            StyleString = "";
            GxWebStd.gx_checkbox_ctrl( context, chkavActivate_Internalname, StringUtil.BoolToStr( AV6activate), "", "Activate", 1, chkavActivate.Enabled, "true", "", StyleString, ClassString, "", "", TempTags+" onclick="+"\"gx.fn.checkboxClick(13, this, 'true', 'false',"+"''"+");"+"gx.evt.onchange(this, event);\""+" onblur=\""+""+";gx.evt.onblur(this,13);\"");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+chkavRequirehmac_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, chkavRequirehmac_Internalname, "Accept HMAC-signed requests only (no Bearer)", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Check box */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 18,'',false,'',0)\"";
            ClassString = "Attribute";
            StyleString = "";
            GxWebStd.gx_checkbox_ctrl( context, chkavRequirehmac_Internalname, StringUtil.BoolToStr( AV18requireHmac), "", "Accept HMAC-signed requests only (no Bearer)", 1, chkavRequirehmac.Enabled, "true", "", StyleString, ClassString, "", "", TempTags+" onclick="+"\"gx.fn.checkboxClick(18, this, 'true', 'false',"+"''"+");"+"gx.evt.onchange(this, event);\""+" onblur=\""+""+";gx.evt.onblur(this,18);\"");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 21,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttSave_Internalname, "", "Save", bttSave_Jsonclick, 5, "Save", "", StyleString, ClassString, bttSave_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"E\\'SAVE\\'."+"'", TempTags, "", context.GetButtonType( ), "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 23,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttCancel_Internalname, "", "Cancel", bttCancel_Jsonclick, 7, "Cancel", "", StyleString, ClassString, bttCancel_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"e11341_client"+"'", TempTags, "", 2, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbnoapikey_Internalname, "This HSM has no API key yet, so it refuses every call. Click Regenerate API key.", "", "", lblTbnoapikey_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", lblTbnoapikey_Visible, 1, 0, 0, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 29,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttRegenerateapikey_Internalname, "", "Regenerate API key", bttRegenerateapikey_Jsonclick, 5, "Regenerate API key", "", StyleString, ClassString, bttRegenerateapikey_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"E\\'REGENERATE API KEY\\'."+"'", TempTags, "", context.GetButtonType( ), "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, divApikeytable_Internalname, divApikeytable_Visible, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbapikey_Internalname, "The API key of the HSM. Copy it now and keep it with the program that calls the HSM: it is not shown again. If you lose it, regenerate it.", "", "", lblTbapikey_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavApikeyshown_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavApikeyshown_Internalname, "API key", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 40,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavApikeyshown_Internalname, StringUtil.RTrim( AV16apiKeyShown), StringUtil.RTrim( context.localUtil.Format( AV16apiKeyShown, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,40);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavApikeyshown_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtavApikeyshown_Enabled, 0, "text", "", 64, "chr", 1, "row", 64, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 43,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttCopyapikey_Internalname, "", "Copy API key", bttCopyapikey_Jsonclick, 7, "Copy API key", "", StyleString, ClassString, 1, 1, "standard", "'"+""+"'"+",false,"+"'"+"e12341_client"+"'", TempTags, "", 2, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 col-sm-6", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 45,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttDone_Internalname, "", "Done", bttDone_Jsonclick, 7, "Done", "", StyleString, ClassString, 1, 1, "standard", "'"+""+"'"+",false,"+"'"+"e13341_client"+"'", TempTags, "", 2, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, divRubyhsmtable_Internalname, divRubyhsmtable_Visible, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+chkavOnruby_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, chkavOnruby_Internalname, "The HSM lives on Ruby (branch 7000)", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Check box */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 53,'',false,'',0)\"";
            ClassString = "Attribute";
            StyleString = "";
            GxWebStd.gx_checkbox_ctrl( context, chkavOnruby_Internalname, StringUtil.BoolToStr( AV41onRuby), "", "The HSM lives on Ruby (branch 7000)", 1, chkavOnruby.Enabled, "true", "", StyleString, ClassString, "", "", TempTags+" onclick="+"\"gx.fn.checkboxClick(53, this, 'true', 'false',"+"''"+");"+"gx.evt.onchange(this, event);\""+" onblur=\""+""+";gx.evt.onblur(this,53);\"");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbrubyhsm_Internalname, lblTbrubyhsm_Caption, "", "", lblTbrubyhsm_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, divGenerationtable_Internalname, divGenerationtable_Visible, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbgeneration_Internalname, lblTbgeneration_Caption, "", "", lblTbgeneration_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "Subtitle", 0, "", 1, 1, 0, 0, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbgenerationhelp_Internalname, "Write this number down: you need it to finish rotations, and after a restore of the wallet.", "", "", lblTbgenerationhelp_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbrotationpending_Internalname, lblTbrotationpending_Caption, "", "", lblTbrotationpending_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "WarningMessages", 0, "", lblTbrotationpending_Visible, 1, 0, 0, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 71,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttRotatehsmkeys_Internalname, "", "Rotate HSM keys", bttRotatehsmkeys_Jsonclick, 7, "Rotate HSM keys", "", StyleString, ClassString, 1, 1, "standard", "'"+""+"'"+",false,"+"'"+"e14341_client"+"'", TempTags, "", 2, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, divUnfinishedtable_Internalname, divUnfinishedtable_Visible, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbunfinished_Internalname, lblTbunfinished_Caption, "", "", lblTbunfinished_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "WarningMessages", 0, "", 1, 1, 0, 0, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+cmbavFinishgeneration_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, cmbavFinishgeneration_Internalname, "Generation to finish", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 82,'',false,'',0)\"";
            /* ComboBox */
            GxWebStd.gx_combobox_ctrl1( context, cmbavFinishgeneration, cmbavFinishgeneration_Internalname, StringUtil.Trim( StringUtil.Str( (decimal)(AV27finishGeneration), 7, 0)), 1, cmbavFinishgeneration_Jsonclick, 0, "'"+""+"'"+",false,"+"'"+""+"'", "int", "", 1, cmbavFinishgeneration.Enabled, 0, 0, 0, "em", 0, "", "", "Attribute", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,82);\"", "", true, 0, "HLP_HSM/HSMconfig.htm");
            cmbavFinishgeneration.CurrentValue = StringUtil.Trim( StringUtil.Str( (decimal)(AV27finishGeneration), 7, 0));
            AssignProp("", false, cmbavFinishgeneration_Internalname, "Values", (string)(cmbavFinishgeneration.ToJavascriptSource()), true);
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 85,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttFinishrotation_Internalname, "", "Finish rotation", bttFinishrotation_Jsonclick, 7, "Finish rotation", "", StyleString, ClassString, 1, 1, "standard", "'"+""+"'"+",false,"+"'"+"e15341_client"+"'", TempTags, "", 2, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbfindresult_Internalname, lblTbfindresult_Caption, "", "", lblTbfindresult_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", lblTbfindresult_Visible, 1, 0, 0, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, divRestoretable_Internalname, divRestoretable_Visible, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbrestoretitle_Internalname, "After a restore of the wallet", "", "", lblTbrestoretitle_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "Subtitle", 0, "", 1, 1, 0, 0, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbrestorehelp_Internalname, "A restored wallet starts at generation 1. If its HSM had rotated its keys, give the generation you wrote down, or one public key your programs know with its index: the generation is then searched when the wallet is opened again.", "", "", lblTbrestorehelp_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "TextBlock", 0, "", 1, 1, 0, 0, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavRestoregeneration_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavRestoregeneration_Internalname, "Generation", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 102,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavRestoregeneration_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(AV35restoreGeneration), 7, 0, ".", "")), StringUtil.LTrim( ((edtavRestoregeneration_Enabled!=0) ? context.localUtil.Format( (decimal)(AV35restoreGeneration), "ZZZZZZ9") : context.localUtil.Format( (decimal)(AV35restoreGeneration), "ZZZZZZ9"))), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,102);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavRestoregeneration_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtavRestoregeneration_Enabled, 0, "text", "1", 7, "chr", 1, "row", 7, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 105,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttSetgeneration_Internalname, "", "Set generation", bttSetgeneration_Jsonclick, 5, "Set generation", "", StyleString, ClassString, 1, 1, "standard", "'"+""+"'"+",false,"+"'"+"E\\'SET GENERATION\\'."+"'", TempTags, "", context.GetButtonType( ), "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", edtavFindindex_Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavFindindex_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavFindindex_Internalname, "Index", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 110,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavFindindex_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(AV23findIndex), 9, 0, ".", "")), StringUtil.LTrim( ((edtavFindindex_Enabled!=0) ? context.localUtil.Format( (decimal)(AV23findIndex), "ZZZZZZZZ9") : context.localUtil.Format( (decimal)(AV23findIndex), "ZZZZZZZZ9"))), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,110);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavFindindex_Jsonclick, 0, "Attribute", "", "", "", "", edtavFindindex_Visible, edtavFindindex_Enabled, 0, "text", "1", 9, "chr", 1, "row", 9, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", edtavFindpubkey_Visible, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtavFindpubkey_Internalname+"\"", "", "div");
            /* Attribute/Variable Label */
            GxWebStd.gx_label_element( context, edtavFindpubkey_Internalname, "Public key", "col-sm-3 AttributeLabel", 1, true, "");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
            /* Single line edit */
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 115,'',false,'',0)\"";
            GxWebStd.gx_single_line_edit( context, edtavFindpubkey_Internalname, StringUtil.RTrim( AV25findPubKey), StringUtil.RTrim( context.localUtil.Format( AV25findPubKey, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,115);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtavFindpubkey_Jsonclick, 0, "Attribute", "", "", "", "", edtavFindpubkey_Visible, edtavFindpubkey_Enabled, 0, "text", "", 80, "chr", 1, "row", 100, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            TempTags = "  onfocus=\"gx.evt.onfocus(this, 118,'',false,'',0)\"";
            ClassString = "Button";
            StyleString = "";
            GxWebStd.gx_button_ctrl( context, bttFindmygeneration_Internalname, "", "Find my generation", bttFindmygeneration_Jsonclick, 5, "Find my generation", "", StyleString, ClassString, bttFindmygeneration_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"E\\'FIND MY GENERATION\\'."+"'", TempTags, "", context.GetButtonType( ), "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* Text block */
            GxWebStd.gx_label_ctrl( context, lblTbfindpending_Internalname, "Find my generation is waiting: open the wallet again to run it.", "", "", lblTbfindpending_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "WarningMessages", 0, "", lblTbfindpending_Visible, 1, 0, 0, "HLP_HSM/HSMconfig.htm");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
            /* Div Control */
            GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
            /* User Defined Control */
            ucUc_clipboard_v11.Render(context, "wallet.uc_clipboard_v1", Uc_clipboard_v11_Internalname, "UC_CLIPBOARD_V11Container");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
            GxWebStd.gx_div_end( context, "start", "top", "div");
         }
         wbLoad = true;
      }

      protected void START342( )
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
         Form.Meta.addItem("description", "HSMconfig", 0) ;
         context.wjLoc = "";
         context.nUserReturn = 0;
         context.wbHandled = 0;
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
         }
         wbErr = false;
         STRUP340( ) ;
      }

      protected void WS342( )
      {
         START342( ) ;
         EVT342( ) ;
      }

      protected void EVT342( )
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
                              E16342 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "'SAVE'") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: 'Save' */
                              E17342 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "'REGENERATE API KEY'") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: 'Regenerate API key' */
                              E18342 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "GX.EXTENSIONS.WEB.DIALOGS.ONCONFIRMCLOSED") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              E19342 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "'SET GENERATION'") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: 'Set generation' */
                              E20342 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "'FIND MY GENERATION'") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: 'Find my generation' */
                              E21342 ();
                           }
                           else if ( StringUtil.StrCmp(sEvt, "LOAD") == 0 )
                           {
                              context.wbHandled = 1;
                              dynload_actions( ) ;
                              /* Execute user event: Load */
                              E22342 ();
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

      protected void WE342( )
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

      protected void PA342( )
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
               GX_FocusControl = edtavHsmderivationpath_Internalname;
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
         AV6activate = StringUtil.StrToBool( StringUtil.BoolToStr( AV6activate));
         AssignAttri("", false, "AV6activate", AV6activate);
         AV18requireHmac = StringUtil.StrToBool( StringUtil.BoolToStr( AV18requireHmac));
         AssignAttri("", false, "AV18requireHmac", AV18requireHmac);
         AV41onRuby = StringUtil.StrToBool( StringUtil.BoolToStr( AV41onRuby));
         AssignAttri("", false, "AV41onRuby", AV41onRuby);
         if ( cmbavFinishgeneration.ItemCount > 0 )
         {
            AV27finishGeneration = (int)(Math.Round(NumberUtil.Val( cmbavFinishgeneration.getValidValue(StringUtil.Trim( StringUtil.Str( (decimal)(AV27finishGeneration), 7, 0))), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "AV27finishGeneration", StringUtil.LTrimStr( (decimal)(AV27finishGeneration), 7, 0));
         }
         if ( context.isAjaxRequest( ) )
         {
            cmbavFinishgeneration.CurrentValue = StringUtil.Trim( StringUtil.Str( (decimal)(AV27finishGeneration), 7, 0));
            AssignProp("", false, cmbavFinishgeneration_Internalname, "Values", cmbavFinishgeneration.ToJavascriptSource(), true);
         }
      }

      public void Refresh( )
      {
         send_integrity_hashes( ) ;
         RF342( ) ;
         if ( isFullAjaxMode( ) )
         {
            send_integrity_footer_hashes( ) ;
         }
      }

      protected void initialize_formulas( )
      {
         /* GeneXus formulas. */
         edtavHsmderivationpath_Enabled = 0;
         AssignProp("", false, edtavHsmderivationpath_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtavHsmderivationpath_Enabled), 5, 0), true);
         edtavApikeyshown_Enabled = 0;
         AssignProp("", false, edtavApikeyshown_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtavApikeyshown_Enabled), 5, 0), true);
      }

      protected void RF342( )
      {
         initialize_formulas( ) ;
         clear_multi_value_controls( ) ;
         gxdyncontrolsrefreshing = true;
         fix_multi_value_controls( ) ;
         gxdyncontrolsrefreshing = false;
         if ( ! context.WillRedirect( ) && ( context.nUserReturn != 1 ) )
         {
            /* Execute user event: Load */
            E22342 ();
            WB340( ) ;
         }
      }

      protected void send_integrity_lvl_hashes342( )
      {
         GxWebStd.gx_boolean_hidden_field( context, "vISRUBYWALLET", AV40isRubyWallet);
         GxWebStd.gx_hidden_field( context, "gxhash_vISRUBYWALLET", GetSecureSignedToken( "", AV40isRubyWallet, context));
      }

      protected void before_start_formulas( )
      {
         edtavHsmderivationpath_Enabled = 0;
         AssignProp("", false, edtavHsmderivationpath_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtavHsmderivationpath_Enabled), 5, 0), true);
         edtavApikeyshown_Enabled = 0;
         AssignProp("", false, edtavApikeyshown_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtavApikeyshown_Enabled), 5, 0), true);
         fix_multi_value_controls( ) ;
      }

      protected void STRUP340( )
      {
         /* Before Start, stand alone formulas. */
         before_start_formulas( ) ;
         /* Execute Start event if defined. */
         context.wbGlbDoneStart = 0;
         /* Execute user event: Start */
         E16342 ();
         context.wbGlbDoneStart = 1;
         /* After Start, stand alone formulas. */
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
            /* Read saved SDTs. */
            /* Read saved values. */
            AV34pendingAction = cgiGet( "vPENDINGACTION");
            AV28generation = (int)(Math.Round(context.localUtil.CToN( cgiGet( "vGENERATION"), ".", ","), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "AV28generation", StringUtil.LTrimStr( (decimal)(AV28generation), 7, 0));
            AV20savedRequireHmac = StringUtil.StrToBool( cgiGet( "vSAVEDREQUIREHMAC"));
            AssignAttri("", false, "AV20savedRequireHmac", AV20savedRequireHmac);
            AV19savedActivate = StringUtil.StrToBool( cgiGet( "vSAVEDACTIVATE"));
            AssignAttri("", false, "AV19savedActivate", AV19savedActivate);
            /* Read variables values. */
            AV5hsmDerivationPath = cgiGet( edtavHsmderivationpath_Internalname);
            AssignAttri("", false, "AV5hsmDerivationPath", AV5hsmDerivationPath);
            AV6activate = StringUtil.StrToBool( cgiGet( chkavActivate_Internalname));
            AssignAttri("", false, "AV6activate", AV6activate);
            AV18requireHmac = StringUtil.StrToBool( cgiGet( chkavRequirehmac_Internalname));
            AssignAttri("", false, "AV18requireHmac", AV18requireHmac);
            AV16apiKeyShown = cgiGet( edtavApikeyshown_Internalname);
            AssignAttri("", false, "AV16apiKeyShown", AV16apiKeyShown);
            AV41onRuby = StringUtil.StrToBool( cgiGet( chkavOnruby_Internalname));
            AssignAttri("", false, "AV41onRuby", AV41onRuby);
            cmbavFinishgeneration.CurrentValue = cgiGet( cmbavFinishgeneration_Internalname);
            AV27finishGeneration = (int)(Math.Round(NumberUtil.Val( cgiGet( cmbavFinishgeneration_Internalname), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "AV27finishGeneration", StringUtil.LTrimStr( (decimal)(AV27finishGeneration), 7, 0));
            if ( ( ( context.localUtil.CToN( cgiGet( edtavRestoregeneration_Internalname), ".", ",") < Convert.ToDecimal( 0 )) ) || ( ( context.localUtil.CToN( cgiGet( edtavRestoregeneration_Internalname), ".", ",") > Convert.ToDecimal( 9999999 )) ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_badnum", ""), 1, "vRESTOREGENERATION");
               GX_FocusControl = edtavRestoregeneration_Internalname;
               AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               wbErr = true;
               AV35restoreGeneration = 0;
               AssignAttri("", false, "AV35restoreGeneration", StringUtil.LTrimStr( (decimal)(AV35restoreGeneration), 7, 0));
            }
            else
            {
               AV35restoreGeneration = (int)(Math.Round(context.localUtil.CToN( cgiGet( edtavRestoregeneration_Internalname), ".", ","), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "AV35restoreGeneration", StringUtil.LTrimStr( (decimal)(AV35restoreGeneration), 7, 0));
            }
            if ( ( ( context.localUtil.CToN( cgiGet( edtavFindindex_Internalname), ".", ",") < Convert.ToDecimal( 0 )) ) || ( ( context.localUtil.CToN( cgiGet( edtavFindindex_Internalname), ".", ",") > Convert.ToDecimal( 999999999 )) ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_badnum", ""), 1, "vFINDINDEX");
               GX_FocusControl = edtavFindindex_Internalname;
               AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               wbErr = true;
               AV23findIndex = 0;
               AssignAttri("", false, "AV23findIndex", StringUtil.LTrimStr( (decimal)(AV23findIndex), 9, 0));
            }
            else
            {
               AV23findIndex = (int)(Math.Round(context.localUtil.CToN( cgiGet( edtavFindindex_Internalname), ".", ","), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "AV23findIndex", StringUtil.LTrimStr( (decimal)(AV23findIndex), 9, 0));
            }
            AV25findPubKey = cgiGet( edtavFindpubkey_Internalname);
            AssignAttri("", false, "AV25findPubKey", AV25findPubKey);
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
         E16342 ();
         if (returnInSub) return;
      }

      protected void E16342( )
      {
         /* Start Routine */
         returnInSub = false;
         GXt_SdtWallet1 = AV11wallet;
         new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
         AV11wallet = GXt_SdtWallet1;
         bttSave_Visible = 0;
         AssignProp("", false, bttSave_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttSave_Visible), 5, 0), true);
         bttCancel_Visible = 0;
         AssignProp("", false, bttCancel_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttCancel_Visible), 5, 0), true);
         divApikeytable_Visible = 0;
         AssignProp("", false, divApikeytable_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(divApikeytable_Visible), 5, 0), true);
         if ( StringUtil.StrCmp(AV11wallet.gxTpr_Networktype, "MainNet") == 0 )
         {
            AV5hsmDerivationPath = "m/86'/0'/0'" + "/" + "6000'";
            AssignAttri("", false, "AV5hsmDerivationPath", AV5hsmDerivationPath);
         }
         else if ( StringUtil.StrCmp(AV11wallet.gxTpr_Networktype, "TestNet") == 0 )
         {
            AV5hsmDerivationPath = "m/86'/1'/0'" + "/" + "6000'";
            AssignAttri("", false, "AV5hsmDerivationPath", AV5hsmDerivationPath);
         }
         else if ( StringUtil.StrCmp(AV11wallet.gxTpr_Networktype, "RegTest") == 0 )
         {
            AV5hsmDerivationPath = "m/86'/1'/0'" + "/" + "6000'";
            AssignAttri("", false, "AV5hsmDerivationPath", AV5hsmDerivationPath);
         }
         else
         {
            AV13error = "Network Type not sopported";
         }
         AV5hsmDerivationPath = StringUtil.Trim( AV5hsmDerivationPath) + "/<generation>'/<index>'";
         AssignAttri("", false, "AV5hsmDerivationPath", AV5hsmDerivationPath);
         AV40isRubyWallet = false;
         AssignAttri("", false, "AV40isRubyWallet", AV40isRubyWallet);
         GxWebStd.gx_hidden_field( context, "gxhash_vISRUBYWALLET", GetSecureSignedToken( "", AV40isRubyWallet, context));
         if ( StringUtil.StrCmp(AV11wallet.gxTpr_Keystorage, "Ruby") == 0 )
         {
            AV40isRubyWallet = true;
            AssignAttri("", false, "AV40isRubyWallet", AV40isRubyWallet);
            GxWebStd.gx_hidden_field( context, "gxhash_vISRUBYWALLET", GetSecureSignedToken( "", AV40isRubyWallet, context));
         }
         /* Execute user subroutine: 'LOAD SETTINGS' */
         S112 ();
         if (returnInSub) return;
         AV19savedActivate = AV6activate;
         AssignAttri("", false, "AV19savedActivate", AV19savedActivate);
         AV20savedRequireHmac = AV18requireHmac;
         AssignAttri("", false, "AV20savedRequireHmac", AV20savedRequireHmac);
         /* Execute user subroutine: 'SHOW STATE' */
         S122 ();
         if (returnInSub) return;
      }

      protected void E17342( )
      {
         /* 'Save' Routine */
         returnInSub = false;
         new GeneXus.Programs.hsm.savehsmsettings(context ).execute(  AV6activate,  AV18requireHmac, out  AV16apiKeyShown, out  AV13error) ;
         AssignAttri("", false, "AV16apiKeyShown", AV16apiKeyShown);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
         {
            AV19savedActivate = AV6activate;
            AssignAttri("", false, "AV19savedActivate", AV19savedActivate);
            AV20savedRequireHmac = AV18requireHmac;
            AssignAttri("", false, "AV20savedRequireHmac", AV20savedRequireHmac);
            bttSave_Visible = 0;
            AssignProp("", false, bttSave_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttSave_Visible), 5, 0), true);
            bttCancel_Visible = 0;
            AssignProp("", false, bttCancel_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttCancel_Visible), 5, 0), true);
            if ( AV6activate )
            {
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV16apiKeyShown)) )
               {
                  this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"success",(string)"HSM saved",(string)""}, true);
               }
               else
               {
                  AV17hasApiKey = true;
                  AssignAttri("", false, "AV17hasApiKey", AV17hasApiKey);
                  divApikeytable_Visible = 1;
                  AssignProp("", false, divApikeytable_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(divApikeytable_Visible), 5, 0), true);
                  this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"success",(string)"HSM Ready",(string)"Copy the API key, then open the wallet again to start the HSM"}, true);
               }
            }
            else
            {
               AV17hasApiKey = false;
               AssignAttri("", false, "AV17hasApiKey", AV17hasApiKey);
               AV16apiKeyShown = "";
               AssignAttri("", false, "AV16apiKeyShown", AV16apiKeyShown);
               divApikeytable_Visible = 0;
               AssignProp("", false, divApikeytable_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(divApikeytable_Visible), 5, 0), true);
               this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"warning",(string)"HSM De-activated",(string)"De-Activated"}, true);
            }
            /* Execute user subroutine: 'LOAD SETTINGS' */
            S112 ();
            if (returnInSub) return;
            /* Execute user subroutine: 'SHOW STATE' */
            S122 ();
            if (returnInSub) return;
         }
         else
         {
            GX_msglist.addItem(AV13error);
         }
         /*  Sending Event outputs  */
         cmbavFinishgeneration.CurrentValue = StringUtil.Trim( StringUtil.Str( (decimal)(AV27finishGeneration), 7, 0));
         AssignProp("", false, cmbavFinishgeneration_Internalname, "Values", cmbavFinishgeneration.ToJavascriptSource(), true);
      }

      protected void E18342( )
      {
         /* 'Regenerate API key' Routine */
         returnInSub = false;
         new GeneXus.Programs.hsm.regeneratehsmapikey(context ).execute( out  AV16apiKeyShown, out  AV13error) ;
         AssignAttri("", false, "AV16apiKeyShown", AV16apiKeyShown);
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
         {
            AV17hasApiKey = true;
            AssignAttri("", false, "AV17hasApiKey", AV17hasApiKey);
            divApikeytable_Visible = 1;
            AssignProp("", false, divApikeytable_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(divApikeytable_Visible), 5, 0), true);
            this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"success",(string)"New API key",(string)"The old API key no longer works"}, true);
            /* Execute user subroutine: 'SHOW STATE' */
            S122 ();
            if (returnInSub) return;
         }
         else
         {
            GX_msglist.addItem(AV13error);
         }
         /*  Sending Event outputs  */
      }

      protected void E19342( )
      {
         /* Extensions\Web\Dialog_Onconfirmclosed Routine */
         returnInSub = false;
         if ( ! AV38UserResponse && ( StringUtil.StrCmp(AV34pendingAction, "onruby") == 0 ) )
         {
            AV41onRuby = (bool)(!AV41onRuby);
            AssignAttri("", false, "AV41onRuby", AV41onRuby);
         }
         if ( AV38UserResponse )
         {
            if ( StringUtil.StrCmp(AV34pendingAction, "onruby") == 0 )
            {
               new GeneXus.Programs.hsm.sethsmonruby(context ).execute(  AV41onRuby, out  AV13error) ;
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
               {
                  if ( AV41onRuby )
                  {
                     this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"success",(string)"The HSM lives on Ruby",(string)"Start it from the password page of this wallet: Start the HSM on Ruby"}, true);
                  }
                  else
                  {
                     this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"success",(string)"The HSM lives in memory",(string)"It starts when the wallet is opened again"}, true);
                  }
               }
               else
               {
                  AV41onRuby = (bool)(!AV41onRuby);
                  AssignAttri("", false, "AV41onRuby", AV41onRuby);
                  GX_msglist.addItem(AV13error);
               }
            }
            else if ( StringUtil.StrCmp(AV34pendingAction, "rotate") == 0 )
            {
               new GeneXus.Programs.hsm.rotatehsmkeys(context ).execute( out  AV30newGeneration, out  AV13error) ;
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
               {
                  this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"success",(string)"HSM keys rotated","Open the wallet again to start generation "+StringUtil.Trim( StringUtil.Str( (decimal)(AV30newGeneration), 10, 0))}, true);
               }
               else
               {
                  GX_msglist.addItem(AV13error);
               }
            }
            else if ( StringUtil.StrCmp(AV34pendingAction, "finish") == 0 )
            {
               new GeneXus.Programs.hsm.finishhsmrotation(context ).execute(  AV27finishGeneration, out  AV13error) ;
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
               {
                  this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"success",(string)"Rotation finished","Generation "+StringUtil.Trim( StringUtil.Str( (decimal)(AV27finishGeneration), 10, 0))+" no longer decrypts"}, true);
               }
               else
               {
                  GX_msglist.addItem(AV13error);
               }
            }
            /* Execute user subroutine: 'LOAD SETTINGS' */
            S112 ();
            if (returnInSub) return;
            /* Execute user subroutine: 'SHOW STATE' */
            S122 ();
            if (returnInSub) return;
         }
         AV34pendingAction = "";
         AssignAttri("", false, "AV34pendingAction", AV34pendingAction);
         /*  Sending Event outputs  */
         cmbavFinishgeneration.CurrentValue = StringUtil.Trim( StringUtil.Str( (decimal)(AV27finishGeneration), 7, 0));
         AssignProp("", false, cmbavFinishgeneration_Internalname, "Values", cmbavFinishgeneration.ToJavascriptSource(), true);
      }

      protected void E20342( )
      {
         /* 'Set generation' Routine */
         returnInSub = false;
         new GeneXus.Programs.hsm.sethsmgeneration(context ).execute(  AV35restoreGeneration,  0,  "", out  AV13error) ;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
         {
            this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"success",(string)"Generation set","Open the wallet again to start generation "+StringUtil.Trim( StringUtil.Str( (decimal)(AV35restoreGeneration), 10, 0))}, true);
            /* Execute user subroutine: 'LOAD SETTINGS' */
            S112 ();
            if (returnInSub) return;
            /* Execute user subroutine: 'SHOW STATE' */
            S122 ();
            if (returnInSub) return;
         }
         else
         {
            GX_msglist.addItem(AV13error);
         }
         /*  Sending Event outputs  */
         cmbavFinishgeneration.CurrentValue = StringUtil.Trim( StringUtil.Str( (decimal)(AV27finishGeneration), 7, 0));
         AssignProp("", false, cmbavFinishgeneration_Internalname, "Values", cmbavFinishgeneration.ToJavascriptSource(), true);
      }

      protected void E21342( )
      {
         /* 'Find my generation' Routine */
         returnInSub = false;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV25findPubKey))) )
         {
            GX_msglist.addItem("Paste a public key of this HSM, and its index");
         }
         else
         {
            new GeneXus.Programs.hsm.sethsmgeneration(context ).execute(  0,  AV23findIndex,  AV25findPubKey, out  AV13error) ;
            if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
            {
               this.executeExternalObjectMethod("", false, "GlobalEvents", "ShowMsg", new Object[] {(string)"success",(string)"Find my generation",(string)"Open the wallet again: the generation is searched then"}, true);
               AV25findPubKey = "";
               AssignAttri("", false, "AV25findPubKey", AV25findPubKey);
               /* Execute user subroutine: 'LOAD SETTINGS' */
               S112 ();
               if (returnInSub) return;
               /* Execute user subroutine: 'SHOW STATE' */
               S122 ();
               if (returnInSub) return;
            }
            else
            {
               GX_msglist.addItem(AV13error);
            }
         }
         /*  Sending Event outputs  */
         cmbavFinishgeneration.CurrentValue = StringUtil.Trim( StringUtil.Str( (decimal)(AV27finishGeneration), 7, 0));
         AssignProp("", false, cmbavFinishgeneration_Internalname, "Values", cmbavFinishgeneration.ToJavascriptSource(), true);
      }

      protected void S112( )
      {
         /* 'LOAD SETTINGS' Routine */
         returnInSub = false;
         new GeneXus.Programs.hsm.gethsmsettings(context ).execute( out  AV6activate, out  AV18requireHmac, out  AV17hasApiKey, out  AV28generation, out  AV22decryptOnlyGenerations, out  AV36runningGeneration, out  AV24findPending, out  AV26findResult, out  AV13error, out  AV41onRuby) ;
         AssignAttri("", false, "AV6activate", AV6activate);
         AssignAttri("", false, "AV18requireHmac", AV18requireHmac);
         AssignAttri("", false, "AV17hasApiKey", AV17hasApiKey);
         AssignAttri("", false, "AV28generation", StringUtil.LTrimStr( (decimal)(AV28generation), 7, 0));
         AssignAttri("", false, "AV24findPending", AV24findPending);
         AssignAttri("", false, "AV26findResult", AV26findResult);
         AssignAttri("", false, "AV41onRuby", AV41onRuby);
         if ( AV41onRuby )
         {
            AV5hsmDerivationPath = StringUtil.StringReplace( AV5hsmDerivationPath, "6000'", "7000'");
            AssignAttri("", false, "AV5hsmDerivationPath", AV5hsmDerivationPath);
            lblTbrubyhsm_Caption = "The HSM lives on Ruby: its keys never leave Ruby, and Ruby checks every request itself (HMAC-signed requests only). Start it from the password page of this wallet (Start the HSM on Ruby): Ruby then works only as the HSM until it restarts. Rotate, Finish and Set generation are confirmed on Ruby. Its keys (7000') are not the keys of the HSM in memory (6000'): data encrypted with one can not be decrypted with the other, and each one rotates on its own.";
            AssignProp("", false, lblTbrubyhsm_Internalname, "Caption", lblTbrubyhsm_Caption, true);
         }
         else
         {
            AV5hsmDerivationPath = StringUtil.StringReplace( AV5hsmDerivationPath, "7000'", "6000'");
            AssignAttri("", false, "AV5hsmDerivationPath", AV5hsmDerivationPath);
            lblTbrubyhsm_Caption = "Keep the HSM on Ruby instead of in the memory of this computer: its keys never leave Ruby. The HSM on Ruby uses other keys (7000' instead of 6000'): data encrypted with one HSM can not be decrypted with the other, and each one keeps its own generations.";
            AssignProp("", false, lblTbrubyhsm_Internalname, "Caption", lblTbrubyhsm_Caption, true);
         }
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV13error)) )
         {
            GX_msglist.addItem(AV13error);
         }
         lblTbgeneration_Caption = "HSM key generation: "+StringUtil.Trim( StringUtil.Str( (decimal)(AV28generation), 10, 0));
         AssignProp("", false, lblTbgeneration_Internalname, "Caption", lblTbgeneration_Caption, true);
         if ( ( AV36runningGeneration > 0 ) && ( AV36runningGeneration != AV28generation ) )
         {
            lblTbrotationpending_Caption = "Generation "+StringUtil.Trim( StringUtil.Str( (decimal)(AV28generation), 10, 0))+" starts when the wallet is opened again. Until then the HSM keeps using generation "+StringUtil.Trim( StringUtil.Str( (decimal)(AV36runningGeneration), 10, 0))+".";
            AssignProp("", false, lblTbrotationpending_Internalname, "Caption", lblTbrotationpending_Caption, true);
            lblTbrotationpending_Visible = 1;
            AssignProp("", false, lblTbrotationpending_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblTbrotationpending_Visible), 5, 0), true);
         }
         else
         {
            lblTbrotationpending_Visible = 0;
            AssignProp("", false, lblTbrotationpending_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblTbrotationpending_Visible), 5, 0), true);
         }
         cmbavFinishgeneration.removeAllItems();
         cmbavFinishgeneration.addItem("0", "Choose a generation", 0);
         AV37unfinishedList = "";
         AV39unfinishedCount = 0;
         AV33parts = GxRegex.Split(AV22decryptOnlyGenerations,",");
         AV42GXV1 = 1;
         while ( AV42GXV1 <= AV33parts.Count )
         {
            AV32part = AV33parts.GetString(AV42GXV1);
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV32part))) )
            {
               AV31oneGeneration = (int)(Math.Round(NumberUtil.Val( AV32part, "."), 18, MidpointRounding.ToEven));
               cmbavFinishgeneration.addItem(StringUtil.Trim( StringUtil.Str( (decimal)(AV31oneGeneration), 7, 0)), "Generation "+StringUtil.Trim( StringUtil.Str( (decimal)(AV31oneGeneration), 10, 0)), 0);
               AV39unfinishedCount = (short)(AV39unfinishedCount+1);
               if ( String.IsNullOrEmpty(StringUtil.RTrim( AV37unfinishedList)) )
               {
                  AV37unfinishedList = StringUtil.Trim( StringUtil.Str( (decimal)(AV31oneGeneration), 10, 0));
               }
               else
               {
                  AV37unfinishedList = StringUtil.Trim( AV37unfinishedList) + ", " + StringUtil.Trim( StringUtil.Str( (decimal)(AV31oneGeneration), 10, 0));
               }
            }
            AV42GXV1 = (int)(AV42GXV1+1);
         }
         AV27finishGeneration = 0;
         AssignAttri("", false, "AV27finishGeneration", StringUtil.LTrimStr( (decimal)(AV27finishGeneration), 7, 0));
         AV29hasUnfinished = (bool)(!String.IsNullOrEmpty(StringUtil.RTrim( AV37unfinishedList)));
         AssignAttri("", false, "AV29hasUnfinished", AV29hasUnfinished);
         if ( AV29hasUnfinished )
         {
            if ( AV39unfinishedCount == 1 )
            {
               lblTbunfinished_Caption = "The rotation of generation "+StringUtil.Trim( AV37unfinishedList)+" has not been finished: data encrypted to it can still be decrypted. Finish it when its data has been encrypted again (reencrypt).";
               AssignProp("", false, lblTbunfinished_Internalname, "Caption", lblTbunfinished_Caption, true);
            }
            else
            {
               lblTbunfinished_Caption = "The rotations of generations "+StringUtil.Trim( AV37unfinishedList)+" have not been finished: data encrypted to them can still be decrypted. Finish each one when its data has been encrypted again (reencrypt).";
               AssignProp("", false, lblTbunfinished_Internalname, "Caption", lblTbunfinished_Caption, true);
            }
         }
         lblTbfindresult_Caption = StringUtil.Trim( AV26findResult);
         AssignProp("", false, lblTbfindresult_Internalname, "Caption", lblTbfindresult_Caption, true);
         if ( ( AV28generation == 1 ) && ! AV29hasUnfinished )
         {
            AV21canRestore = true;
            AssignAttri("", false, "AV21canRestore", AV21canRestore);
         }
         else
         {
            AV21canRestore = false;
            AssignAttri("", false, "AV21canRestore", AV21canRestore);
         }
      }

      protected void S122( )
      {
         /* 'SHOW STATE' Routine */
         returnInSub = false;
         bttRegenerateapikey_Visible = (AV19savedActivate ? 1 : 0);
         AssignProp("", false, bttRegenerateapikey_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttRegenerateapikey_Visible), 5, 0), true);
         lblTbnoapikey_Visible = (AV19savedActivate&&!AV17hasApiKey ? 1 : 0);
         AssignProp("", false, lblTbnoapikey_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblTbnoapikey_Visible), 5, 0), true);
         divGenerationtable_Visible = (AV19savedActivate ? 1 : 0);
         AssignProp("", false, divGenerationtable_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(divGenerationtable_Visible), 5, 0), true);
         divUnfinishedtable_Visible = (AV19savedActivate&&AV29hasUnfinished ? 1 : 0);
         AssignProp("", false, divUnfinishedtable_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(divUnfinishedtable_Visible), 5, 0), true);
         lblTbfindresult_Visible = (AV19savedActivate&&!String.IsNullOrEmpty(StringUtil.RTrim( StringUtil.Trim( AV26findResult))) ? 1 : 0);
         AssignProp("", false, lblTbfindresult_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblTbfindresult_Visible), 5, 0), true);
         divRestoretable_Visible = (AV19savedActivate&&AV21canRestore ? 1 : 0);
         AssignProp("", false, divRestoretable_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(divRestoretable_Visible), 5, 0), true);
         divRubyhsmtable_Visible = (AV19savedActivate&&AV40isRubyWallet ? 1 : 0);
         AssignProp("", false, divRubyhsmtable_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(divRubyhsmtable_Visible), 5, 0), true);
         bttFindmygeneration_Visible = (!AV41onRuby ? 1 : 0);
         AssignProp("", false, bttFindmygeneration_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttFindmygeneration_Visible), 5, 0), true);
         edtavFindindex_Visible = (!AV41onRuby ? 1 : 0);
         AssignProp("", false, edtavFindindex_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavFindindex_Visible), 5, 0), true);
         edtavFindpubkey_Visible = (!AV41onRuby ? 1 : 0);
         AssignProp("", false, edtavFindpubkey_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(edtavFindpubkey_Visible), 5, 0), true);
         chkavRequirehmac.Enabled = (!AV41onRuby ? 1 : 0);
         AssignProp("", false, chkavRequirehmac_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(chkavRequirehmac.Enabled), 5, 0), true);
         lblTbfindpending_Visible = (AV24findPending ? 1 : 0);
         AssignProp("", false, lblTbfindpending_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(lblTbfindpending_Visible), 5, 0), true);
      }

      protected void nextLoad( )
      {
      }

      protected void E22342( )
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
         PA342( ) ;
         WS342( ) ;
         WE342( ) ;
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
            context.AddJavascriptSource(StringUtil.RTrim( ((string)Form.Jscriptsrc.Item(idxLst))), "?20261269254255", true, true, false);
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
         context.AddJavascriptSource("hsm/hsmconfig.js", "?20261269254255", false, true, false);
         context.AddJavascriptSource("web-extension/gx-web-extensions.js", "", false, true, false);
         context.AddJavascriptSource("UserControls/Wallet.UC_Clipboard_v1Render.js", "", false, true, false);
         /* End function include_jscripts */
      }

      protected void init_web_controls( )
      {
         chkavActivate.Name = "vACTIVATE";
         chkavActivate.WebTags = "";
         chkavActivate.Caption = "Activate";
         AssignProp("", false, chkavActivate_Internalname, "TitleCaption", chkavActivate.Caption, true);
         chkavActivate.CheckedValue = "false";
         AV6activate = StringUtil.StrToBool( StringUtil.BoolToStr( AV6activate));
         AssignAttri("", false, "AV6activate", AV6activate);
         chkavRequirehmac.Name = "vREQUIREHMAC";
         chkavRequirehmac.WebTags = "";
         chkavRequirehmac.Caption = "Accept HMAC-signed requests only (no Bearer)";
         AssignProp("", false, chkavRequirehmac_Internalname, "TitleCaption", chkavRequirehmac.Caption, true);
         chkavRequirehmac.CheckedValue = "false";
         AV18requireHmac = StringUtil.StrToBool( StringUtil.BoolToStr( AV18requireHmac));
         AssignAttri("", false, "AV18requireHmac", AV18requireHmac);
         chkavOnruby.Name = "vONRUBY";
         chkavOnruby.WebTags = "";
         chkavOnruby.Caption = "The HSM lives on Ruby (branch 7000)";
         AssignProp("", false, chkavOnruby_Internalname, "TitleCaption", chkavOnruby.Caption, true);
         chkavOnruby.CheckedValue = "false";
         AV41onRuby = StringUtil.StrToBool( StringUtil.BoolToStr( AV41onRuby));
         AssignAttri("", false, "AV41onRuby", AV41onRuby);
         cmbavFinishgeneration.Name = "vFINISHGENERATION";
         cmbavFinishgeneration.WebTags = "";
         if ( cmbavFinishgeneration.ItemCount > 0 )
         {
            AV27finishGeneration = (int)(Math.Round(NumberUtil.Val( cmbavFinishgeneration.getValidValue(StringUtil.Trim( StringUtil.Str( (decimal)(AV27finishGeneration), 7, 0))), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "AV27finishGeneration", StringUtil.LTrimStr( (decimal)(AV27finishGeneration), 7, 0));
         }
         /* End function init_web_controls */
      }

      protected void init_default_properties( )
      {
         edtavHsmderivationpath_Internalname = "vHSMDERIVATIONPATH";
         chkavActivate_Internalname = "vACTIVATE";
         chkavRequirehmac_Internalname = "vREQUIREHMAC";
         bttSave_Internalname = "SAVE";
         bttCancel_Internalname = "CANCEL";
         lblTbnoapikey_Internalname = "TBNOAPIKEY";
         bttRegenerateapikey_Internalname = "REGENERATEAPIKEY";
         lblTbapikey_Internalname = "TBAPIKEY";
         edtavApikeyshown_Internalname = "vAPIKEYSHOWN";
         bttCopyapikey_Internalname = "COPYAPIKEY";
         bttDone_Internalname = "DONE";
         divApikeytable_Internalname = "APIKEYTABLE";
         chkavOnruby_Internalname = "vONRUBY";
         lblTbrubyhsm_Internalname = "TBRUBYHSM";
         divRubyhsmtable_Internalname = "RUBYHSMTABLE";
         lblTbgeneration_Internalname = "TBGENERATION";
         lblTbgenerationhelp_Internalname = "TBGENERATIONHELP";
         lblTbrotationpending_Internalname = "TBROTATIONPENDING";
         bttRotatehsmkeys_Internalname = "ROTATEHSMKEYS";
         lblTbunfinished_Internalname = "TBUNFINISHED";
         cmbavFinishgeneration_Internalname = "vFINISHGENERATION";
         bttFinishrotation_Internalname = "FINISHROTATION";
         divUnfinishedtable_Internalname = "UNFINISHEDTABLE";
         lblTbfindresult_Internalname = "TBFINDRESULT";
         lblTbrestoretitle_Internalname = "TBRESTORETITLE";
         lblTbrestorehelp_Internalname = "TBRESTOREHELP";
         edtavRestoregeneration_Internalname = "vRESTOREGENERATION";
         bttSetgeneration_Internalname = "SETGENERATION";
         edtavFindindex_Internalname = "vFINDINDEX";
         edtavFindpubkey_Internalname = "vFINDPUBKEY";
         bttFindmygeneration_Internalname = "FINDMYGENERATION";
         divRestoretable_Internalname = "RESTORETABLE";
         lblTbfindpending_Internalname = "TBFINDPENDING";
         divGenerationtable_Internalname = "GENERATIONTABLE";
         Uc_clipboard_v11_Internalname = "UC_CLIPBOARD_V11";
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
         chkavOnruby.Caption = "The HSM lives on Ruby (branch 7000)";
         chkavRequirehmac.Caption = "Accept HMAC-signed requests only (no Bearer)";
         chkavActivate.Caption = "Activate";
         lblTbfindpending_Visible = 1;
         bttFindmygeneration_Visible = 1;
         edtavFindpubkey_Jsonclick = "";
         edtavFindpubkey_Enabled = 1;
         edtavFindpubkey_Visible = 1;
         edtavFindindex_Jsonclick = "";
         edtavFindindex_Enabled = 1;
         edtavFindindex_Visible = 1;
         edtavRestoregeneration_Jsonclick = "";
         edtavRestoregeneration_Enabled = 1;
         divRestoretable_Visible = 1;
         lblTbfindresult_Caption = "";
         lblTbfindresult_Visible = 1;
         cmbavFinishgeneration_Jsonclick = "";
         cmbavFinishgeneration.Enabled = 1;
         lblTbunfinished_Caption = "";
         divUnfinishedtable_Visible = 1;
         lblTbrotationpending_Caption = "";
         lblTbrotationpending_Visible = 1;
         lblTbgeneration_Caption = "HSM key generation";
         divGenerationtable_Visible = 1;
         lblTbrubyhsm_Caption = "TBRubyHsm";
         chkavOnruby.Enabled = 1;
         divRubyhsmtable_Visible = 1;
         edtavApikeyshown_Jsonclick = "";
         edtavApikeyshown_Enabled = 1;
         divApikeytable_Visible = 1;
         bttRegenerateapikey_Visible = 1;
         lblTbnoapikey_Visible = 1;
         bttCancel_Visible = 1;
         bttSave_Visible = 1;
         chkavRequirehmac.Enabled = 1;
         chkavActivate.Enabled = 1;
         edtavHsmderivationpath_Enabled = 1;
         Form.Headerrawhtml = "";
         Form.Background = "";
         Form.Textcolor = 0;
         Form.Backcolor = (int)(0xFFFFFF);
         Form.Caption = "HSMconfig";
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
         setEventMetadata("REFRESH","""{"handler":"Refresh","iparms":[{"av":"AV6activate","fld":"vACTIVATE","type":"boolean"},{"av":"AV18requireHmac","fld":"vREQUIREHMAC","type":"boolean"},{"av":"AV41onRuby","fld":"vONRUBY","type":"boolean"},{"av":"AV40isRubyWallet","fld":"vISRUBYWALLET","hsh":true,"type":"boolean"}]}""");
         setEventMetadata("'SAVE'","""{"handler":"E17342","iparms":[{"av":"AV6activate","fld":"vACTIVATE","type":"boolean"},{"av":"AV18requireHmac","fld":"vREQUIREHMAC","type":"boolean"},{"av":"AV5hsmDerivationPath","fld":"vHSMDERIVATIONPATH","type":"char"},{"av":"AV19savedActivate","fld":"vSAVEDACTIVATE","type":"boolean"},{"av":"AV17hasApiKey","fld":"vHASAPIKEY","type":"boolean"},{"av":"AV29hasUnfinished","fld":"vHASUNFINISHED","type":"boolean"},{"av":"AV26findResult","fld":"vFINDRESULT","type":"char"},{"av":"AV21canRestore","fld":"vCANRESTORE","type":"boolean"},{"av":"AV40isRubyWallet","fld":"vISRUBYWALLET","hsh":true,"type":"boolean"},{"av":"AV41onRuby","fld":"vONRUBY","type":"boolean"},{"av":"AV24findPending","fld":"vFINDPENDING","type":"boolean"}]""");
         setEventMetadata("'SAVE'",""","oparms":[{"av":"AV16apiKeyShown","fld":"vAPIKEYSHOWN","type":"char"},{"av":"AV19savedActivate","fld":"vSAVEDACTIVATE","type":"boolean"},{"av":"AV20savedRequireHmac","fld":"vSAVEDREQUIREHMAC","type":"boolean"},{"ctrl":"SAVE","prop":"Visible"},{"ctrl":"CANCEL","prop":"Visible"},{"av":"AV17hasApiKey","fld":"vHASAPIKEY","type":"boolean"},{"av":"divApikeytable_Visible","ctrl":"APIKEYTABLE","prop":"Visible"},{"av":"AV41onRuby","fld":"vONRUBY","type":"boolean"},{"av":"AV26findResult","fld":"vFINDRESULT","type":"char"},{"av":"AV24findPending","fld":"vFINDPENDING","type":"boolean"},{"av":"AV28generation","fld":"vGENERATION","pic":"ZZZZZZ9","type":"int"},{"av":"AV18requireHmac","fld":"vREQUIREHMAC","type":"boolean"},{"av":"AV6activate","fld":"vACTIVATE","type":"boolean"},{"av":"AV5hsmDerivationPath","fld":"vHSMDERIVATIONPATH","type":"char"},{"av":"lblTbrubyhsm_Caption","ctrl":"TBRUBYHSM","prop":"Caption"},{"av":"lblTbgeneration_Caption","ctrl":"TBGENERATION","prop":"Caption"},{"av":"lblTbrotationpending_Caption","ctrl":"TBROTATIONPENDING","prop":"Caption"},{"av":"lblTbrotationpending_Visible","ctrl":"TBROTATIONPENDING","prop":"Visible"},{"av":"cmbavFinishgeneration"},{"av":"AV27finishGeneration","fld":"vFINISHGENERATION","pic":"ZZZZZZ9","type":"int"},{"av":"AV29hasUnfinished","fld":"vHASUNFINISHED","type":"boolean"},{"av":"lblTbunfinished_Caption","ctrl":"TBUNFINISHED","prop":"Caption"},{"av":"lblTbfindresult_Caption","ctrl":"TBFINDRESULT","prop":"Caption"},{"av":"AV21canRestore","fld":"vCANRESTORE","type":"boolean"},{"ctrl":"REGENERATEAPIKEY","prop":"Visible"},{"av":"lblTbnoapikey_Visible","ctrl":"TBNOAPIKEY","prop":"Visible"},{"av":"divGenerationtable_Visible","ctrl":"GENERATIONTABLE","prop":"Visible"},{"av":"divUnfinishedtable_Visible","ctrl":"UNFINISHEDTABLE","prop":"Visible"},{"av":"lblTbfindresult_Visible","ctrl":"TBFINDRESULT","prop":"Visible"},{"av":"divRestoretable_Visible","ctrl":"RESTORETABLE","prop":"Visible"},{"av":"divRubyhsmtable_Visible","ctrl":"RUBYHSMTABLE","prop":"Visible"},{"ctrl":"FINDMYGENERATION","prop":"Visible"},{"av":"edtavFindindex_Visible","ctrl":"vFINDINDEX","prop":"Visible"},{"av":"edtavFindpubkey_Visible","ctrl":"vFINDPUBKEY","prop":"Visible"},{"av":"chkavRequirehmac.Enabled","ctrl":"vREQUIREHMAC","prop":"Enabled"},{"av":"lblTbfindpending_Visible","ctrl":"TBFINDPENDING","prop":"Visible"}]}""");
         setEventMetadata("'REGENERATE API KEY'","""{"handler":"E18342","iparms":[{"av":"AV19savedActivate","fld":"vSAVEDACTIVATE","type":"boolean"},{"av":"AV17hasApiKey","fld":"vHASAPIKEY","type":"boolean"},{"av":"AV29hasUnfinished","fld":"vHASUNFINISHED","type":"boolean"},{"av":"AV26findResult","fld":"vFINDRESULT","type":"char"},{"av":"AV21canRestore","fld":"vCANRESTORE","type":"boolean"},{"av":"AV40isRubyWallet","fld":"vISRUBYWALLET","hsh":true,"type":"boolean"},{"av":"AV41onRuby","fld":"vONRUBY","type":"boolean"},{"av":"AV24findPending","fld":"vFINDPENDING","type":"boolean"}]""");
         setEventMetadata("'REGENERATE API KEY'",""","oparms":[{"av":"AV16apiKeyShown","fld":"vAPIKEYSHOWN","type":"char"},{"av":"AV17hasApiKey","fld":"vHASAPIKEY","type":"boolean"},{"av":"divApikeytable_Visible","ctrl":"APIKEYTABLE","prop":"Visible"},{"ctrl":"REGENERATEAPIKEY","prop":"Visible"},{"av":"lblTbnoapikey_Visible","ctrl":"TBNOAPIKEY","prop":"Visible"},{"av":"divGenerationtable_Visible","ctrl":"GENERATIONTABLE","prop":"Visible"},{"av":"divUnfinishedtable_Visible","ctrl":"UNFINISHEDTABLE","prop":"Visible"},{"av":"lblTbfindresult_Visible","ctrl":"TBFINDRESULT","prop":"Visible"},{"av":"divRestoretable_Visible","ctrl":"RESTORETABLE","prop":"Visible"},{"av":"divRubyhsmtable_Visible","ctrl":"RUBYHSMTABLE","prop":"Visible"},{"ctrl":"FINDMYGENERATION","prop":"Visible"},{"av":"edtavFindindex_Visible","ctrl":"vFINDINDEX","prop":"Visible"},{"av":"edtavFindpubkey_Visible","ctrl":"vFINDPUBKEY","prop":"Visible"},{"av":"chkavRequirehmac.Enabled","ctrl":"vREQUIREHMAC","prop":"Enabled"},{"av":"lblTbfindpending_Visible","ctrl":"TBFINDPENDING","prop":"Visible"}]}""");
         setEventMetadata("'COPY API KEY'","""{"handler":"E12341","iparms":[{"av":"AV16apiKeyShown","fld":"vAPIKEYSHOWN","type":"char"}]}""");
         setEventMetadata("'DONE'","""{"handler":"E13341","iparms":[]""");
         setEventMetadata("'DONE'",""","oparms":[{"av":"AV16apiKeyShown","fld":"vAPIKEYSHOWN","type":"char"},{"av":"divApikeytable_Visible","ctrl":"APIKEYTABLE","prop":"Visible"}]}""");
         setEventMetadata("'CANCEL'","""{"handler":"E11341","iparms":[{"av":"AV19savedActivate","fld":"vSAVEDACTIVATE","type":"boolean"},{"av":"AV20savedRequireHmac","fld":"vSAVEDREQUIREHMAC","type":"boolean"}]""");
         setEventMetadata("'CANCEL'",""","oparms":[{"av":"AV6activate","fld":"vACTIVATE","type":"boolean"},{"av":"AV18requireHmac","fld":"vREQUIREHMAC","type":"boolean"},{"ctrl":"SAVE","prop":"Visible"},{"ctrl":"CANCEL","prop":"Visible"}]}""");
         setEventMetadata("'ROTATE HSM KEYS'","""{"handler":"E14341","iparms":[{"av":"AV28generation","fld":"vGENERATION","pic":"ZZZZZZ9","type":"int"}]""");
         setEventMetadata("'ROTATE HSM KEYS'",""","oparms":[{"av":"AV34pendingAction","fld":"vPENDINGACTION","type":"char"}]}""");
         setEventMetadata("'FINISH ROTATION'","""{"handler":"E15341","iparms":[{"av":"cmbavFinishgeneration"},{"av":"AV27finishGeneration","fld":"vFINISHGENERATION","pic":"ZZZZZZ9","type":"int"}]""");
         setEventMetadata("'FINISH ROTATION'",""","oparms":[{"av":"AV34pendingAction","fld":"vPENDINGACTION","type":"char"}]}""");
         setEventMetadata("GX.EXTENSIONS.WEB.DIALOGS.ONCONFIRMCLOSED","""{"handler":"E19342","iparms":[{"av":"AV38UserResponse","fld":"vUSERRESPONSE","type":"boolean"},{"av":"AV34pendingAction","fld":"vPENDINGACTION","type":"char"},{"av":"AV41onRuby","fld":"vONRUBY","type":"boolean"},{"av":"cmbavFinishgeneration"},{"av":"AV27finishGeneration","fld":"vFINISHGENERATION","pic":"ZZZZZZ9","type":"int"},{"av":"AV5hsmDerivationPath","fld":"vHSMDERIVATIONPATH","type":"char"},{"av":"AV19savedActivate","fld":"vSAVEDACTIVATE","type":"boolean"},{"av":"AV17hasApiKey","fld":"vHASAPIKEY","type":"boolean"},{"av":"AV29hasUnfinished","fld":"vHASUNFINISHED","type":"boolean"},{"av":"AV26findResult","fld":"vFINDRESULT","type":"char"},{"av":"AV21canRestore","fld":"vCANRESTORE","type":"boolean"},{"av":"AV40isRubyWallet","fld":"vISRUBYWALLET","hsh":true,"type":"boolean"},{"av":"AV24findPending","fld":"vFINDPENDING","type":"boolean"}]""");
         setEventMetadata("GX.EXTENSIONS.WEB.DIALOGS.ONCONFIRMCLOSED",""","oparms":[{"av":"AV41onRuby","fld":"vONRUBY","type":"boolean"},{"av":"AV34pendingAction","fld":"vPENDINGACTION","type":"char"},{"av":"AV26findResult","fld":"vFINDRESULT","type":"char"},{"av":"AV24findPending","fld":"vFINDPENDING","type":"boolean"},{"av":"AV28generation","fld":"vGENERATION","pic":"ZZZZZZ9","type":"int"},{"av":"AV17hasApiKey","fld":"vHASAPIKEY","type":"boolean"},{"av":"AV18requireHmac","fld":"vREQUIREHMAC","type":"boolean"},{"av":"AV6activate","fld":"vACTIVATE","type":"boolean"},{"av":"AV5hsmDerivationPath","fld":"vHSMDERIVATIONPATH","type":"char"},{"av":"lblTbrubyhsm_Caption","ctrl":"TBRUBYHSM","prop":"Caption"},{"av":"lblTbgeneration_Caption","ctrl":"TBGENERATION","prop":"Caption"},{"av":"lblTbrotationpending_Caption","ctrl":"TBROTATIONPENDING","prop":"Caption"},{"av":"lblTbrotationpending_Visible","ctrl":"TBROTATIONPENDING","prop":"Visible"},{"av":"cmbavFinishgeneration"},{"av":"AV27finishGeneration","fld":"vFINISHGENERATION","pic":"ZZZZZZ9","type":"int"},{"av":"AV29hasUnfinished","fld":"vHASUNFINISHED","type":"boolean"},{"av":"lblTbunfinished_Caption","ctrl":"TBUNFINISHED","prop":"Caption"},{"av":"lblTbfindresult_Caption","ctrl":"TBFINDRESULT","prop":"Caption"},{"av":"AV21canRestore","fld":"vCANRESTORE","type":"boolean"},{"ctrl":"REGENERATEAPIKEY","prop":"Visible"},{"av":"lblTbnoapikey_Visible","ctrl":"TBNOAPIKEY","prop":"Visible"},{"av":"divGenerationtable_Visible","ctrl":"GENERATIONTABLE","prop":"Visible"},{"av":"divUnfinishedtable_Visible","ctrl":"UNFINISHEDTABLE","prop":"Visible"},{"av":"lblTbfindresult_Visible","ctrl":"TBFINDRESULT","prop":"Visible"},{"av":"divRestoretable_Visible","ctrl":"RESTORETABLE","prop":"Visible"},{"av":"divRubyhsmtable_Visible","ctrl":"RUBYHSMTABLE","prop":"Visible"},{"ctrl":"FINDMYGENERATION","prop":"Visible"},{"av":"edtavFindindex_Visible","ctrl":"vFINDINDEX","prop":"Visible"},{"av":"edtavFindpubkey_Visible","ctrl":"vFINDPUBKEY","prop":"Visible"},{"av":"chkavRequirehmac.Enabled","ctrl":"vREQUIREHMAC","prop":"Enabled"},{"av":"lblTbfindpending_Visible","ctrl":"TBFINDPENDING","prop":"Visible"}]}""");
         setEventMetadata("'SET GENERATION'","""{"handler":"E20342","iparms":[{"av":"AV35restoreGeneration","fld":"vRESTOREGENERATION","pic":"ZZZZZZ9","type":"int"},{"av":"AV5hsmDerivationPath","fld":"vHSMDERIVATIONPATH","type":"char"},{"av":"AV19savedActivate","fld":"vSAVEDACTIVATE","type":"boolean"},{"av":"AV17hasApiKey","fld":"vHASAPIKEY","type":"boolean"},{"av":"AV29hasUnfinished","fld":"vHASUNFINISHED","type":"boolean"},{"av":"AV26findResult","fld":"vFINDRESULT","type":"char"},{"av":"AV21canRestore","fld":"vCANRESTORE","type":"boolean"},{"av":"AV40isRubyWallet","fld":"vISRUBYWALLET","hsh":true,"type":"boolean"},{"av":"AV41onRuby","fld":"vONRUBY","type":"boolean"},{"av":"AV24findPending","fld":"vFINDPENDING","type":"boolean"}]""");
         setEventMetadata("'SET GENERATION'",""","oparms":[{"av":"AV41onRuby","fld":"vONRUBY","type":"boolean"},{"av":"AV26findResult","fld":"vFINDRESULT","type":"char"},{"av":"AV24findPending","fld":"vFINDPENDING","type":"boolean"},{"av":"AV28generation","fld":"vGENERATION","pic":"ZZZZZZ9","type":"int"},{"av":"AV17hasApiKey","fld":"vHASAPIKEY","type":"boolean"},{"av":"AV18requireHmac","fld":"vREQUIREHMAC","type":"boolean"},{"av":"AV6activate","fld":"vACTIVATE","type":"boolean"},{"av":"AV5hsmDerivationPath","fld":"vHSMDERIVATIONPATH","type":"char"},{"av":"lblTbrubyhsm_Caption","ctrl":"TBRUBYHSM","prop":"Caption"},{"av":"lblTbgeneration_Caption","ctrl":"TBGENERATION","prop":"Caption"},{"av":"lblTbrotationpending_Caption","ctrl":"TBROTATIONPENDING","prop":"Caption"},{"av":"lblTbrotationpending_Visible","ctrl":"TBROTATIONPENDING","prop":"Visible"},{"av":"cmbavFinishgeneration"},{"av":"AV27finishGeneration","fld":"vFINISHGENERATION","pic":"ZZZZZZ9","type":"int"},{"av":"AV29hasUnfinished","fld":"vHASUNFINISHED","type":"boolean"},{"av":"lblTbunfinished_Caption","ctrl":"TBUNFINISHED","prop":"Caption"},{"av":"lblTbfindresult_Caption","ctrl":"TBFINDRESULT","prop":"Caption"},{"av":"AV21canRestore","fld":"vCANRESTORE","type":"boolean"},{"ctrl":"REGENERATEAPIKEY","prop":"Visible"},{"av":"lblTbnoapikey_Visible","ctrl":"TBNOAPIKEY","prop":"Visible"},{"av":"divGenerationtable_Visible","ctrl":"GENERATIONTABLE","prop":"Visible"},{"av":"divUnfinishedtable_Visible","ctrl":"UNFINISHEDTABLE","prop":"Visible"},{"av":"lblTbfindresult_Visible","ctrl":"TBFINDRESULT","prop":"Visible"},{"av":"divRestoretable_Visible","ctrl":"RESTORETABLE","prop":"Visible"},{"av":"divRubyhsmtable_Visible","ctrl":"RUBYHSMTABLE","prop":"Visible"},{"ctrl":"FINDMYGENERATION","prop":"Visible"},{"av":"edtavFindindex_Visible","ctrl":"vFINDINDEX","prop":"Visible"},{"av":"edtavFindpubkey_Visible","ctrl":"vFINDPUBKEY","prop":"Visible"},{"av":"chkavRequirehmac.Enabled","ctrl":"vREQUIREHMAC","prop":"Enabled"},{"av":"lblTbfindpending_Visible","ctrl":"TBFINDPENDING","prop":"Visible"}]}""");
         setEventMetadata("'FIND MY GENERATION'","""{"handler":"E21342","iparms":[{"av":"AV25findPubKey","fld":"vFINDPUBKEY","type":"char"},{"av":"AV23findIndex","fld":"vFINDINDEX","pic":"ZZZZZZZZ9","type":"int"},{"av":"AV5hsmDerivationPath","fld":"vHSMDERIVATIONPATH","type":"char"},{"av":"AV19savedActivate","fld":"vSAVEDACTIVATE","type":"boolean"},{"av":"AV17hasApiKey","fld":"vHASAPIKEY","type":"boolean"},{"av":"AV29hasUnfinished","fld":"vHASUNFINISHED","type":"boolean"},{"av":"AV26findResult","fld":"vFINDRESULT","type":"char"},{"av":"AV21canRestore","fld":"vCANRESTORE","type":"boolean"},{"av":"AV40isRubyWallet","fld":"vISRUBYWALLET","hsh":true,"type":"boolean"},{"av":"AV41onRuby","fld":"vONRUBY","type":"boolean"},{"av":"AV24findPending","fld":"vFINDPENDING","type":"boolean"}]""");
         setEventMetadata("'FIND MY GENERATION'",""","oparms":[{"av":"AV25findPubKey","fld":"vFINDPUBKEY","type":"char"},{"av":"AV41onRuby","fld":"vONRUBY","type":"boolean"},{"av":"AV26findResult","fld":"vFINDRESULT","type":"char"},{"av":"AV24findPending","fld":"vFINDPENDING","type":"boolean"},{"av":"AV28generation","fld":"vGENERATION","pic":"ZZZZZZ9","type":"int"},{"av":"AV17hasApiKey","fld":"vHASAPIKEY","type":"boolean"},{"av":"AV18requireHmac","fld":"vREQUIREHMAC","type":"boolean"},{"av":"AV6activate","fld":"vACTIVATE","type":"boolean"},{"av":"AV5hsmDerivationPath","fld":"vHSMDERIVATIONPATH","type":"char"},{"av":"lblTbrubyhsm_Caption","ctrl":"TBRUBYHSM","prop":"Caption"},{"av":"lblTbgeneration_Caption","ctrl":"TBGENERATION","prop":"Caption"},{"av":"lblTbrotationpending_Caption","ctrl":"TBROTATIONPENDING","prop":"Caption"},{"av":"lblTbrotationpending_Visible","ctrl":"TBROTATIONPENDING","prop":"Visible"},{"av":"cmbavFinishgeneration"},{"av":"AV27finishGeneration","fld":"vFINISHGENERATION","pic":"ZZZZZZ9","type":"int"},{"av":"AV29hasUnfinished","fld":"vHASUNFINISHED","type":"boolean"},{"av":"lblTbunfinished_Caption","ctrl":"TBUNFINISHED","prop":"Caption"},{"av":"lblTbfindresult_Caption","ctrl":"TBFINDRESULT","prop":"Caption"},{"av":"AV21canRestore","fld":"vCANRESTORE","type":"boolean"},{"ctrl":"REGENERATEAPIKEY","prop":"Visible"},{"av":"lblTbnoapikey_Visible","ctrl":"TBNOAPIKEY","prop":"Visible"},{"av":"divGenerationtable_Visible","ctrl":"GENERATIONTABLE","prop":"Visible"},{"av":"divUnfinishedtable_Visible","ctrl":"UNFINISHEDTABLE","prop":"Visible"},{"av":"lblTbfindresult_Visible","ctrl":"TBFINDRESULT","prop":"Visible"},{"av":"divRestoretable_Visible","ctrl":"RESTORETABLE","prop":"Visible"},{"av":"divRubyhsmtable_Visible","ctrl":"RUBYHSMTABLE","prop":"Visible"},{"ctrl":"FINDMYGENERATION","prop":"Visible"},{"av":"edtavFindindex_Visible","ctrl":"vFINDINDEX","prop":"Visible"},{"av":"edtavFindpubkey_Visible","ctrl":"vFINDPUBKEY","prop":"Visible"},{"av":"chkavRequirehmac.Enabled","ctrl":"vREQUIREHMAC","prop":"Enabled"},{"av":"lblTbfindpending_Visible","ctrl":"TBFINDPENDING","prop":"Visible"}]}""");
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
         AV26findResult = "";
         AV34pendingAction = "";
         GX_FocusControl = "";
         Form = new GXWebForm();
         sPrefix = "";
         TempTags = "";
         ClassString = "";
         StyleString = "";
         AV5hsmDerivationPath = "";
         bttSave_Jsonclick = "";
         bttCancel_Jsonclick = "";
         lblTbnoapikey_Jsonclick = "";
         bttRegenerateapikey_Jsonclick = "";
         lblTbapikey_Jsonclick = "";
         AV16apiKeyShown = "";
         bttCopyapikey_Jsonclick = "";
         bttDone_Jsonclick = "";
         lblTbrubyhsm_Jsonclick = "";
         lblTbgeneration_Jsonclick = "";
         lblTbgenerationhelp_Jsonclick = "";
         lblTbrotationpending_Jsonclick = "";
         bttRotatehsmkeys_Jsonclick = "";
         lblTbunfinished_Jsonclick = "";
         bttFinishrotation_Jsonclick = "";
         lblTbfindresult_Jsonclick = "";
         lblTbrestoretitle_Jsonclick = "";
         lblTbrestorehelp_Jsonclick = "";
         bttSetgeneration_Jsonclick = "";
         AV25findPubKey = "";
         bttFindmygeneration_Jsonclick = "";
         lblTbfindpending_Jsonclick = "";
         ucUc_clipboard_v11 = new GXUserControl();
         sEvt = "";
         EvtGridId = "";
         EvtRowId = "";
         sEvtType = "";
         AV11wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV13error = "";
         AV22decryptOnlyGenerations = "";
         AV37unfinishedList = "";
         AV33parts = new GxSimpleCollection<string>();
         AV32part = "";
         BackMsgLst = new msglist();
         LclMsgLst = new msglist();
         /* GeneXus formulas. */
         edtavHsmderivationpath_Enabled = 0;
         edtavApikeyshown_Enabled = 0;
      }

      private short nGotPars ;
      private short GxWebError ;
      private short gxajaxcallmode ;
      private short wbEnd ;
      private short wbStart ;
      private short nDonePA ;
      private short gxcookieaux ;
      private short AV39unfinishedCount ;
      private short nGXWrapped ;
      private int AV28generation ;
      private int edtavHsmderivationpath_Enabled ;
      private int bttSave_Visible ;
      private int bttCancel_Visible ;
      private int lblTbnoapikey_Visible ;
      private int bttRegenerateapikey_Visible ;
      private int divApikeytable_Visible ;
      private int edtavApikeyshown_Enabled ;
      private int divRubyhsmtable_Visible ;
      private int divGenerationtable_Visible ;
      private int lblTbrotationpending_Visible ;
      private int divUnfinishedtable_Visible ;
      private int AV27finishGeneration ;
      private int lblTbfindresult_Visible ;
      private int divRestoretable_Visible ;
      private int AV35restoreGeneration ;
      private int edtavRestoregeneration_Enabled ;
      private int edtavFindindex_Visible ;
      private int AV23findIndex ;
      private int edtavFindindex_Enabled ;
      private int edtavFindpubkey_Visible ;
      private int edtavFindpubkey_Enabled ;
      private int bttFindmygeneration_Visible ;
      private int lblTbfindpending_Visible ;
      private int AV30newGeneration ;
      private int AV36runningGeneration ;
      private int AV42GXV1 ;
      private int AV31oneGeneration ;
      private int idxLst ;
      private string gxfirstwebparm ;
      private string gxfirstwebparm_bkp ;
      private string sDynURL ;
      private string FormProcess ;
      private string bodyStyle ;
      private string GXKey ;
      private string AV26findResult ;
      private string AV34pendingAction ;
      private string GX_FocusControl ;
      private string sPrefix ;
      private string divMaintable_Internalname ;
      private string edtavHsmderivationpath_Internalname ;
      private string TempTags ;
      private string ClassString ;
      private string StyleString ;
      private string AV5hsmDerivationPath ;
      private string chkavActivate_Internalname ;
      private string chkavRequirehmac_Internalname ;
      private string bttSave_Internalname ;
      private string bttSave_Jsonclick ;
      private string bttCancel_Internalname ;
      private string bttCancel_Jsonclick ;
      private string lblTbnoapikey_Internalname ;
      private string lblTbnoapikey_Jsonclick ;
      private string bttRegenerateapikey_Internalname ;
      private string bttRegenerateapikey_Jsonclick ;
      private string divApikeytable_Internalname ;
      private string lblTbapikey_Internalname ;
      private string lblTbapikey_Jsonclick ;
      private string edtavApikeyshown_Internalname ;
      private string AV16apiKeyShown ;
      private string edtavApikeyshown_Jsonclick ;
      private string bttCopyapikey_Internalname ;
      private string bttCopyapikey_Jsonclick ;
      private string bttDone_Internalname ;
      private string bttDone_Jsonclick ;
      private string divRubyhsmtable_Internalname ;
      private string chkavOnruby_Internalname ;
      private string lblTbrubyhsm_Internalname ;
      private string lblTbrubyhsm_Caption ;
      private string lblTbrubyhsm_Jsonclick ;
      private string divGenerationtable_Internalname ;
      private string lblTbgeneration_Internalname ;
      private string lblTbgeneration_Caption ;
      private string lblTbgeneration_Jsonclick ;
      private string lblTbgenerationhelp_Internalname ;
      private string lblTbgenerationhelp_Jsonclick ;
      private string lblTbrotationpending_Internalname ;
      private string lblTbrotationpending_Caption ;
      private string lblTbrotationpending_Jsonclick ;
      private string bttRotatehsmkeys_Internalname ;
      private string bttRotatehsmkeys_Jsonclick ;
      private string divUnfinishedtable_Internalname ;
      private string lblTbunfinished_Internalname ;
      private string lblTbunfinished_Caption ;
      private string lblTbunfinished_Jsonclick ;
      private string cmbavFinishgeneration_Internalname ;
      private string cmbavFinishgeneration_Jsonclick ;
      private string bttFinishrotation_Internalname ;
      private string bttFinishrotation_Jsonclick ;
      private string lblTbfindresult_Internalname ;
      private string lblTbfindresult_Caption ;
      private string lblTbfindresult_Jsonclick ;
      private string divRestoretable_Internalname ;
      private string lblTbrestoretitle_Internalname ;
      private string lblTbrestoretitle_Jsonclick ;
      private string lblTbrestorehelp_Internalname ;
      private string lblTbrestorehelp_Jsonclick ;
      private string edtavRestoregeneration_Internalname ;
      private string edtavRestoregeneration_Jsonclick ;
      private string bttSetgeneration_Internalname ;
      private string bttSetgeneration_Jsonclick ;
      private string edtavFindindex_Internalname ;
      private string edtavFindindex_Jsonclick ;
      private string edtavFindpubkey_Internalname ;
      private string AV25findPubKey ;
      private string edtavFindpubkey_Jsonclick ;
      private string bttFindmygeneration_Internalname ;
      private string bttFindmygeneration_Jsonclick ;
      private string lblTbfindpending_Internalname ;
      private string lblTbfindpending_Jsonclick ;
      private string Uc_clipboard_v11_Internalname ;
      private string sEvt ;
      private string EvtGridId ;
      private string EvtRowId ;
      private string sEvtType ;
      private string AV13error ;
      private string AV22decryptOnlyGenerations ;
      private string AV37unfinishedList ;
      private string AV32part ;
      private bool entryPointCalled ;
      private bool toggleJsOutput ;
      private bool AV40isRubyWallet ;
      private bool AV19savedActivate ;
      private bool AV17hasApiKey ;
      private bool AV29hasUnfinished ;
      private bool AV21canRestore ;
      private bool AV24findPending ;
      private bool AV20savedRequireHmac ;
      private bool AV38UserResponse ;
      private bool wbLoad ;
      private bool AV6activate ;
      private bool AV18requireHmac ;
      private bool AV41onRuby ;
      private bool Rfr0gs ;
      private bool wbErr ;
      private bool gxdyncontrolsrefreshing ;
      private bool returnInSub ;
      private GXUserControl ucUc_clipboard_v11 ;
      private GXWebForm Form ;
      private IGxDataStore dsDefault ;
      private GXCheckbox chkavActivate ;
      private GXCheckbox chkavRequirehmac ;
      private GXCheckbox chkavOnruby ;
      private GXCombobox cmbavFinishgeneration ;
      private GeneXus.Programs.wallet.SdtWallet AV11wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GxSimpleCollection<string> AV33parts ;
      private msglist BackMsgLst ;
      private msglist LclMsgLst ;
   }

}
