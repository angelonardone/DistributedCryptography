---
title: Questions and answers
description: The questions people ask first about Distributed Cryptography - custody, backups, passwords, privacy and cost.
---

## The basics

### What is Distributed Cryptography?

A digital vault and Bitcoin wallet that runs on your own computer or server. Besides holding bitcoin, it
encrypts your notes, files and passwords, and it lets people you trust help you back up, share or inherit what
you protect. See [What is Distributed Cryptography?](/introduction/)

### Is it a web site? I use it from my browser.

No. The application runs **on your machine** and your browser is only its screen. The address
`http://localhost:5000` means "this computer". Nothing you type there goes to a web site of ours.

### Who holds my keys?

You do, and only you. They are created on your computer and stored there, encrypted with your password, or they
are created and kept on [Ruby](/wallet/ruby/), our hardware key. We never receive them, so we cannot move your
money, and we cannot give your keys to anybody.

### Do I need a hardware wallet?

No. A wallet whose keys are in a file on your computer, protected by your password, is enough for most people.

If you want the keys out of the computer, **Ruby** is our own hardware key: a small device with a screen and three
buttons, built on an M5Stack Basic board that costs about USD 40 (or an M5Stack FIRE,
about USD 50, for larger group payments). Ruby creates your words on its own screen,
keeps the keys, and signs every payment after you check it on the device. A Ruby wallet does everything a
software wallet does, backups with people you trust and shared wallets included. See [Ruby hardware key](/wallet/ruby/).

### Which systems does it run on?

Windows, Mac and Linux, and anywhere Docker runs. See [Install](/install/).

### Can I see the source code?

Yes. The code is public on [GitHub](https://github.com/angelonardone/DistributedCryptography). The
[license](/reference/license/) lets you read it, audit it and [build it yourself](/install/build-from-source/).
It is **source-available, not open source**: it is free for individuals and for companies with fewer than 100 people
and less than USD 1 million of revenue a year; larger companies need a commercial license. You may change it for
your own use, but not distribute changed versions.

## Passwords and backups

### I forgot my password. Can you reset it?

No. Nobody can. Your password is not stored anywhere, and in a software wallet it is part of how your keys are
made. (In a [Ruby](/wallet/ruby/), Trezor or Jade wallet it is not: the password only protects the wallet file, and
the words alone restore the wallet.)

What you can do depends on what you prepared:

- If you have a [Consensus Backup](/groups/consensus-backup/), the members of the group can restore your wallet,
  and you choose a new password.
- If you have a [Time-Encrypted Vault](/groups/time-encrypted-vault/), its members can restore the wallet after
  the date.
- Otherwise the wallet cannot be opened. This is why we insist on setting up a backup while everything is fine.

### I have my words. Why can I not restore my wallet?

Because a software wallet is made from **your words and your password together**. In the restore page, the field
*passphrase* must contain the password the wallet had when it was created (leave it empty for the words of a
[Ruby](/wallet/ruby/#no-bip39-passphrase), Trezor or Jade wallet), and the wallet type must be the one it had
(BIP86 for a wallet created before the next release). With another password you get a
valid, but different and empty, wallet. See [Restore a wallet](/wallet/restore/).

### What exactly do I need to keep safe?

1. **Your words.**
2. **Your password** (software wallet). Keep it in a different place from the words.
3. **A copy of your wallet folder**, for your encrypted notes, files and passwords.

The first two bring back your bitcoin and your identity. The third brings back the things you stored. With a
[Ruby wallet](/wallet/ruby/) the words are the ones Ruby showed you, and you also need Ruby's PIN to use the device.

### Can I restore my wallet in other software?

Yes. It is a standard wallet: BIP 39 words, with your password as the BIP 39 passphrase (none in a Ruby, Trezor or
Jade wallet), and BIP 84 (native
SegWit) addresses; a wallet created before the next release has BIP 86 (Taproot) addresses. Software that supports
those standards can restore it. See [Bitcoin standards](/security/standards/).

### My computer broke. What did I lose?

Your bitcoin, your user name, your contacts and your groups come back when you restore the wallet and log in
(*Recover contacts from server*, *Recover groups from server*). Your encrypted notes, files, passwords and chat
history were only on that computer, so they come back only if you kept a copy of the wallet folder.

## Backups with other people

### Can the members of my Consensus Backup take my money?

Not one of them alone, and not fewer than the minimum you chose. But **enough members together can restore your
wallet**: that is what the backup is. Choose people you trust and a minimum that takes a real agreement. You are
warned when someone starts a restore and you can stop it. See
[Consensus Backup](/groups/consensus-backup/#what-you-are-trusting).

### What is the difference between Consensus Backup and a Time-Encrypted Vault?

In a Consensus Backup the members can restore **at any time**, as soon as enough of them agree. In a
Time-Encrypted Vault they can restore **only after a date**, which you keep pushing forward. The first is for
"I lost my wallet". The second is for "I am no longer here".

### What if I forget to renew my Time-Encrypted Vault?

Then the date arrives and the vault can be opened by the people you chose. That is its purpose. If it happens by
mistake, move your funds to a new wallet. Put a reminder in your calendar.

### What happens if a member of my group loses their wallet?

A member who restores their own wallet (from their words or from their own backup) gets their place in the group
back. If a member is gone for good, the group still works as long as the remaining members reach the minimum.
This is a good reason not to set the minimum equal to the number of members.

## Multisignature

### Which multisignature should I use, Delegated or Multi Signature?

It depends on who should be able to pay alone.

Use the [Delegated Multi Signature Wallet](/groups/delegated/) when the wallet is **yours** and you want
people you trust to be able to spend from it without you: you can always pay alone, and K of the N members can
pay together.

Use the [Multi Signature Wallet](/groups/multisig/) when **nobody** should pay alone, you included. It is the
classic format that other wallets and tools understand.

From the next release both are native SegWit (P2WSH); their Taproot versions are deprecated. See
[Why SegWit, and why Taproot is deprecated](/groups/why-segwit/).

### Can I see my multisignature group in another wallet?

Yes. The **Descriptors** button of the group's *Wallet Balance* tab shows two standard texts that
describe all the addresses of the group. A wallet that understands descriptors, Bitcoin Core for example, shows
the same addresses and coins from them. They hold only public keys: they can watch, never spend. See
[Delegated Multi Signature Wallet](/groups/delegated/#8-see-the-group-in-another-wallet-descriptors) and
[Multi Signature Wallet](/groups/multisig/#7-see-the-group-in-another-wallet-descriptors).

### Do all the signers have to be connected at the same time?

No. Each one signs when they open their wallet. The payment is sent when the last needed signature arrives.

## Privacy

### Do I need an account?

No. There is no registration. For the online features you [log in anonymously](/online/) with a key of your
wallet.

### What can you see about me?

A user name that is a key, not a name. Your contacts, groups and messages are encrypted on your computer before
they reach us. The full list is in [What our servers can see](/security/privacy/).

### Why does my user name look like a bitcoin address?

Because it is made the same way, from a key of your wallet that is used only for logging in. It is not an
address for receiving bitcoin.

## Files

### How large can an encrypted file be?

Up to 1 GB through the browser. Any size with the
[exchange folder](/online/send-files/#large-files-no-upload), because the file does not go through the browser
at all.

### How do I send the encrypted file to the other person?

Any way you like: e-mail, a USB drive, a cloud folder. It can only be opened by the wallet it was encrypted for,
so the channel does not need to be safe.

## Problems

### On Mac the app does not open

macOS blocks apps that are not signed with an Apple Developer ID. See [Install on Mac](/install/mac/) for the
command that allows it.

### I invited a contact and nothing happens

Messages are delivered when the other person has their wallet open and logged in, and it can take about a
minute. See [Contacts](/online/contacts/).

### Something else

Open an issue on [GitHub](https://github.com/angelonardone/DistributedCryptography/issues).
