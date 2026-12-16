using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
namespace GeneXus.Programs.wallet {
   public class gxdomaingrouptype
   {
      private static Hashtable domain = new Hashtable();
      private static Hashtable domainMap;
      static gxdomaingrouptype ()
      {
         domain[(short)0] = "Select Group Type";
         domain[(short)10] = "Wallet Backup";
         domain[(short)30] = "Delegated Multi Signature Wallet (Taproot, deprecated)";
         domain[(short)35] = "Delegated Multi Signature Wallet";
         domain[(short)40] = "Encrypted Passwords";
         domain[(short)20] = "Time Encrypted Vault (Taproot, deprecated)";
         domain[(short)25] = "Time Encrypted Vault";
         domain[(short)50] = "Multi Signature Wallet";
         domain[(short)60] = "Multi Signature Wallet (Taproot, deprecated)";
         domain[(short)70] = "Group Chat";
         domain[(short)80] = "Advanced Delegated Multi Signature Wallet (Taproot, deprecated)";
         domain[(short)90] = "Advanced Multi Signature Wallet (Taproot, deprecated)";
      }

      public static string getDescription( IGxContext context ,
                                           short key )
      {
         string value;
         value = (string)(domain[key]==null?"":domain[key]);
         return value ;
      }

      public static GxSimpleCollection<short> getValues( )
      {
         GxSimpleCollection<short> value = new GxSimpleCollection<short>();
         ArrayList aKeys = new ArrayList(domain.Keys);
         aKeys.Sort();
         foreach (short key in aKeys)
         {
            value.Add(key);
         }
         return value;
      }

      public static short getValue( string key )
      {
         if(domainMap == null)
         {
            domainMap = new Hashtable();
            domainMap["SelectGroupType"] = (short)0;
            domainMap["WalletBackup"] = (short)10;
            domainMap["DelegationMultiSignature"] = (short)30;
            domainMap["DelegatedMultiSignatureSegWit"] = (short)35;
            domainMap["EncryptedPasswords"] = (short)40;
            domainMap["TimeEncryptedVault"] = (short)20;
            domainMap["TimeEncryptedVaultSegWit"] = (short)25;
            domainMap["LegacyMultiSignature"] = (short)50;
            domainMap["MultiSignature"] = (short)60;
            domainMap["GroupChat"] = (short)70;
            domainMap["DelegatedMultiSignature2"] = (short)80;
            domainMap["MultiSignature2"] = (short)90;
         }
         return (short)domainMap[key] ;
      }

   }

}
